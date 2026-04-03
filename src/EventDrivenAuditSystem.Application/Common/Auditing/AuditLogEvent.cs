namespace EventDrivenAuditSystem.Application.Common.Auditing;

public sealed record AuditLogEvent(
    Guid UserId,
    Guid EntityId,
    string Action,
    string EntityName,
    DateTime CreatedAt,
    string? Metadata);
