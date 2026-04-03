namespace EventDrivenAuditSystem.Application.Features.AuditLogs.Queries.GetAuditLogById;

public sealed record GetAuditLogByIdQuery(Guid Id) : IRequest<AuditLogDTO?>;
