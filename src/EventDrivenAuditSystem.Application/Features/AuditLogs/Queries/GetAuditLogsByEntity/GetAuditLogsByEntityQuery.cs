namespace EventDrivenAuditSystem.Application.Features.AuditLogs.Queries.GetAuditLogsByEntity;

public sealed record GetAuditLogsByEntityQuery(string EntityName, Guid EntityId) : IRequest<IReadOnlyList<AuditLogDTO>>;
