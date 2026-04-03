namespace EventDrivenAuditSystem.Application.Features.Users.Commands.UpdateUser;

public sealed record UpdateUserCommand(Guid Id, string FullName, string Email) : IRequest<Result>;
