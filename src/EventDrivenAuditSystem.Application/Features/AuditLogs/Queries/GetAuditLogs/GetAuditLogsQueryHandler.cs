namespace EventDrivenAuditSystem.Application.Features.AuditLogs.Queries.GetAuditLogs;

public sealed class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, IReadOnlyList<AuditLogDTO>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAuditLogsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<AuditLogDTO>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var logs = await _unitOfWork.AuditLogs.GetAllAsync(cancellationToken);

        return logs
            .OrderByDescending(x => x.CreatedAt)
            .Select(log => new AuditLogDTO(log.Id, log.UserId, log.EntityId, log.Action, log.EntityName, log.Metadata, log.CreatedAt))
            .ToList();
    }
}
