namespace EventDrivenAuditSystem.Application.Features.AuditLogs.Queries.GetAuditLogsByEntity;

public sealed class GetAuditLogsByEntityQueryHandler : IRequestHandler<GetAuditLogsByEntityQuery, IReadOnlyList<AuditLogDTO>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAuditLogsByEntityQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<AuditLogDTO>> Handle(GetAuditLogsByEntityQuery request, CancellationToken cancellationToken)
    {
        var logs = await _unitOfWork.AuditLogs.GetByEntityAsync(request.EntityName.Trim(), request.EntityId, cancellationToken);

        return logs
            .Select(log => new AuditLogDTO(log.Id, log.UserId, log.EntityId, log.Action, log.EntityName, log.Metadata, log.CreatedAt))
            .ToList();
    }
}
