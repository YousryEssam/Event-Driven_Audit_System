namespace EventDrivenAuditSystem.Application.Features.AuditLogs.Queries.GetAuditLogs;

public sealed record GetAuditLogsQuery : IRequest<IReadOnlyList<AuditLogDTO>>;
