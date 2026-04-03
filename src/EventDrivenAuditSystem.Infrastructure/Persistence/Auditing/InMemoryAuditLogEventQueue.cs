namespace EventDrivenAuditSystem.Infrastructure.Persistence.Auditing;

public sealed class InMemoryAuditLogEventQueue : IAuditLogEventQueue
{
    private readonly Channel<AuditLogEvent> _channel;

    public InMemoryAuditLogEventQueue()
    {
        var options = new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false,
            AllowSynchronousContinuations = false
        };

        _channel = Channel.CreateUnbounded<AuditLogEvent>(options);
    }

    public bool Enqueue(AuditLogEvent auditEvent)
    {
        return _channel.Writer.TryWrite(auditEvent);
    }

    public IAsyncEnumerable<AuditLogEvent> DequeueAllAsync(CancellationToken cancellationToken)
    {
        return _channel.Reader.ReadAllAsync(cancellationToken);
    }
}
