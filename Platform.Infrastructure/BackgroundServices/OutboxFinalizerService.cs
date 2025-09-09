using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Platform.Application.Common.Interfaces;
using Platform.Infrastructure.Persistence.Common;
using Platform.Infrastructure.Persistence.Core.Services;

namespace Platform.Infrastructure.BackgroundServices;

internal sealed class OutboxFinalizerService : BackgroundService
{
    private readonly ILogger<OutboxFinalizerService> _logger;
    private readonly ISqlConnectionFactory _sqlConnectionFactory;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOutboxNotified _outboxNotified;

    public OutboxFinalizerService(ILogger<OutboxFinalizerService> logger, ISqlConnectionFactory sqlConnectionFactory, IServiceScopeFactory scopeFactory, IOutboxNotified outboxNotified)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _sqlConnectionFactory = sqlConnectionFactory ?? throw new ArgumentNullException(nameof(sqlConnectionFactory));
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _outboxNotified = outboxNotified ?? throw new ArgumentNullException(nameof(outboxNotified));
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var claimed = await GetOutboxRows(stoppingToken);
            if (claimed.Count == 0)
            {
                await _outboxNotified.WaitAsync(null, stoppingToken);
                continue;
            }

            foreach (var row in claimed.TakeWhile(row => !stoppingToken.IsCancellationRequested))
            {
                try
                {
                    await FinalizeFromReservation(row.OperationId, stoppingToken);
                    await MarkSentAsync(row.LegacyOutboxId, stoppingToken);
                }
                catch (SqlException ex) when (IsTransient(ex))
                {

                    _logger.LogWarning(ex, "Transient error finalizing {OperationId}; deferring", row.OperationId);
                    await DeferAsync(row.LegacyOutboxId, row.AttemptCount, stoppingToken);
                }
                catch (SqlException ex)
                {
                    _logger.LogError(ex, "Terminal SQL error for {OperationId}; marking Dead", row.OperationId);
                    await MarkFailedAsync(row.LegacyOutboxId, ex.Message, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error finalizing {OperationId}; marking Dead", row.OperationId);
                    await MarkFailedAsync(row.LegacyOutboxId, ex.Message, stoppingToken);
                }
            }
            
        }
    }

    private async Task FinalizeFromReservation(Guid operationId, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<IFinalizeReservationService>();
        await svc.FinalizeReservation(operationId, ct);
    }
    private async Task<List<OutboxRow>> GetOutboxRows(CancellationToken ct)
    {
        const string sql = """
                           WITH Selection AS
                           (
                                SELECT * FROM dt.LegacyOutbox WITH (READPAST, UPDLOCK, ROWLOCK)
                                WHERE Status = 'PendingNew'
                                    AND VisibilityUtc <= SYSUTCDATETIME()
                           )
                           UPDATE Selection
                            SET Status = 'Processing',
                                AttemptCount = AttemptCount + 1
                            OUTPUT inserted.LegacyOutboxId, inserted.OperationId, inserted.AttemptCount;
                           """;
        using var connection = await _sqlConnectionFactory.GetLegacyConnection(ct);
        
        var command = new CommandDefinition(sql, cancellationToken: ct);
        var rows = await connection.QueryAsync<OutboxRow>(command);
        return rows.ToList();
    }

    private async Task MarkSentAsync(long outboxId, CancellationToken ct)
    {
        using var connection = await _sqlConnectionFactory.GetLegacyConnection(ct);
        const string sql = "UPDATE dt.LegacyOutbox SET Status = 'Sent', ErrorMessage = NULL WHERE LegacyOutboxId = @OutboxId";
        var command = new CommandDefinition(sql, new {OutboxId = outboxId}, cancellationToken: ct);
        await connection.ExecuteAsync(command);
    }

    // I think this is too simplistic, but it's a start'
    private async Task DeferAsync(long outboxId, int attemptCount, CancellationToken ct)
    {
        // simple exponential backoff: 2^n seconds, capped by TransientBackoffSeconds * 8
        var delaySec = Math.Min(2 * (int)Math.Pow(2, Math.Max(0, attemptCount - 1)),
            2 * 8);
        using var connection = await _sqlConnectionFactory.GetLegacyConnection(ct);
        const string sql = "UPDATE dt.LegacyOutbox SET Status = 'PendingNew', VisibilityUtc = DATEADD(SECOND, @delay, GETUTCDATE()) WHERE LegacyOutboxId = @OutboxId";
        var command = new CommandDefinition(sql, new {OutboxId = outboxId, delay = delaySec}, cancellationToken: ct);
        await connection.ExecuteAsync(command);
    }
    
    private async Task MarkFailedAsync(long outboxId, string error, CancellationToken ct)
    {
        using var connection = await _sqlConnectionFactory.GetLegacyConnection(ct);
        const string sql = "UPDATE dt.LegacyOutbox SET Status = 'Dead', ErrorMessage = @Error WHERE LegacyOutboxId = @OutboxId";
        var command = new CommandDefinition(sql, new {OutboxId = outboxId, Error = TrimError(error)}, cancellationToken: ct);
        await connection.ExecuteAsync(command);  
    }
    
    private static string TrimError(string s) => s?.Length > 8000 ? s[..8000] : s ?? "";
    
    private static bool IsTransient(SqlException ex)
    {
        // Azure SQL + SQL Server common transient list
        foreach (SqlError e in ex.Errors)
        {
            if (e.Number is -2 or 1205 or 4060 or 40501 or 40197 or 40540 or 40613 or 49918 or 49919 or 49920)
                return true;
        }
        return false;
    }

    private readonly struct OutboxRow
    {
        public long LegacyOutboxId { get; init; }
        public Guid OperationId { get; init; }
        public int AttemptCount { get; init; }
    }
}