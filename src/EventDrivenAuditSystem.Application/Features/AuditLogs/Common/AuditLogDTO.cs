namespace EventDrivenAuditSystem.Application.Features.AuditLogs.Common;

public sealed record AuditLogDTO(
    Guid Id,
    Guid UserId,
    Guid EntityId,
    string Action,
    string EntityName,
    string? Metadata,
    DateTime CreatedAt);
