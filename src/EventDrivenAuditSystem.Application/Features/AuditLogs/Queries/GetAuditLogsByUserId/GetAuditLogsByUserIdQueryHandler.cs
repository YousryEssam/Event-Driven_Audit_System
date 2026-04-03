namespace EventDrivenAuditSystem.Application.Features.AuditLogs.Queries.GetAuditLogsByUserId;

public sealed class GetAuditLogsByUserIdQueryHandler : IRequestHandler<GetAuditLogsByUserIdQuery, IReadOnlyList<AuditLogDTO>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAuditLogsByUserIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<AuditLogDTO>> Handle(GetAuditLogsByUserIdQuery request, CancellationToken cancellationToken)
    {
        var logs = await _unitOfWork.AuditLogs.GetByUserIdAsync(request.UserId, cancellationToken);

        return logs
            .Select(log => new AuditLogDTO(log.Id, log.UserId, log.EntityId, log.Action, log.EntityName, log.Metadata, log.CreatedAt))
            .ToList();
    }
}
