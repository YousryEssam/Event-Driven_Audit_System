namespace EventDrivenAuditSystem.Application.Features.AuditLogs.Queries.GetAuditLogsByUserId;

public sealed record GetAuditLogsByUserIdQuery(Guid UserId) : IRequest<IReadOnlyList<AuditLogDTO>>;
