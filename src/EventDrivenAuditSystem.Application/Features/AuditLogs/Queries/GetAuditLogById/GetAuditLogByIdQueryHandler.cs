namespace EventDrivenAuditSystem.Application.Features.AuditLogs.Queries.GetAuditLogById;

public sealed class GetAuditLogByIdQueryHandler : IRequestHandler<GetAuditLogByIdQuery, AuditLogDTO?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAuditLogByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AuditLogDTO?> Handle(GetAuditLogByIdQuery request, CancellationToken cancellationToken)
    {
        var log = await _unitOfWork.AuditLogs.GetByIdAsync(request.Id, cancellationToken);
        if (log is null)
        {
            return null;
        }

        return new AuditLogDTO(log.Id, log.UserId, log.EntityId, log.Action, log.EntityName, log.Metadata, log.CreatedAt);
    }
}
