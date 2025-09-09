using System.Data;
using Microsoft.Data.SqlClient;

namespace Platform.Infrastructure.Persistence.Common;

public interface ISqlConnectionFactory
{
    Task<IDbConnection> GetCoreConnection(CancellationToken cancellationToken = default);
    Task<IDbConnection> GetLegacyConnection(CancellationToken cancellationToken = default);
}

internal sealed class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly string _coreConnectionString;
    private readonly string _legacyConnectionString;

    public SqlConnectionFactory(string coreConnectionString, string legacyConnectionString)
    {
        _coreConnectionString = coreConnectionString;
        _legacyConnectionString = legacyConnectionString;
    }

    public async Task<IDbConnection> GetCoreConnection(CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(_coreConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
    
    public async Task<IDbConnection> GetLegacyConnection(CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(_legacyConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;   
    }
}