using System.Threading.Channels;
using Platform.Application.Common.Interfaces;

namespace Platform.Infrastructure.Persistence.Core.Services;

internal interface IOutboxNotified
{
    ValueTask WaitAsync(TimeSpan? timeout = null, CancellationToken cancellationToken = default);
}

internal sealed class OutboxNotifier : IOutboxNotifier, IOutboxNotified, IAsyncDisposable, IDisposable
{
    private readonly Channel<bool> _channel = Channel.CreateUnbounded<bool>(
        new UnboundedChannelOptions { SingleReader = true, SingleWriter = false });

    public void Notify()
    {
        _channel.Writer.TryWrite(true);
    }

    public async ValueTask WaitAsync(TimeSpan? timeout = null, CancellationToken cancellationToken = default)
    {
        while(_channel.Reader.TryRead(out _)) {/* drain */}
        
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if(timeout.HasValue)
            cts.CancelAfter(timeout.Value);
        try
        {
            await _channel.Reader.ReadAsync(cts.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // timed out — just return; the caller will loop and poll again
        }
        
    }

    public ValueTask DisposeAsync()
    {
        _channel.Writer.TryComplete();
        return ValueTask.CompletedTask;
    }

    public void Dispose()
    {
        _channel.Writer.Complete();
    }
}