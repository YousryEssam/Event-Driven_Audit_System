namespace EventDrivenAuditSystem.Application.Common.Auditing;

public interface IAuditLogEventQueue
{
    bool Enqueue(AuditLogEvent auditEvent);
    IAsyncEnumerable<AuditLogEvent> DequeueAllAsync(CancellationToken cancellationToken);
}
