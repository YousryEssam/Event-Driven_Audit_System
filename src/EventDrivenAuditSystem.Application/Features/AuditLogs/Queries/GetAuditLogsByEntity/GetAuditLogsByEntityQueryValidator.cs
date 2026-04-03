namespace EventDrivenAuditSystem.Application.Features.AuditLogs.Queries.GetAuditLogsByEntity;

public sealed class GetAuditLogsByEntityQueryValidator : AbstractValidator<GetAuditLogsByEntityQuery>
{
    public GetAuditLogsByEntityQueryValidator()
    {
        RuleFor(x => x.EntityName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EntityId).NotEmpty();
    }
}
