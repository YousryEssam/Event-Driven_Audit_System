namespace EventDrivenAuditSystem.Infrastructure.Persistence.Auditing;

public sealed class AuditLogBackgroundService : BackgroundService
{
    private readonly IAuditLogEventQueue _auditQueue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AuditLogBackgroundService> _logger;

    public AuditLogBackgroundService(
        IAuditLogEventQueue auditQueue,
        IServiceScopeFactory scopeFactory,
        ILogger<AuditLogBackgroundService> logger)
    {
        _auditQueue = auditQueue;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var auditEvent in _auditQueue.DequeueAllAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                await dbContext.AuditLogs.AddAsync(new AuditLog
                {
                    UserId = auditEvent.UserId,
                    EntityId = auditEvent.EntityId,
                    Action = auditEvent.Action,
                    EntityName = auditEvent.EntityName,
                    Metadata = auditEvent.Metadata,
                    CreatedAt = auditEvent.CreatedAt
                }, stoppingToken);

                await dbContext.SaveChangesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to persist audit event for UserId {UserId} and EntityId {EntityId}.",
                    auditEvent.UserId,
                    auditEvent.EntityId);
            }
        }
    }
}
