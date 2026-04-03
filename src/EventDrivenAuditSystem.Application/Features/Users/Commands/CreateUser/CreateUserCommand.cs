namespace EventDrivenAuditSystem.Application.Features.Users.Commands.CreateUser;

public sealed record CreateUserCommand(string FullName, string Email) : IRequest<Result<Guid>>;