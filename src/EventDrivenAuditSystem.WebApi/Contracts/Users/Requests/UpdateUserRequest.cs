namespace EventDrivenAuditSystem.WebApi.Contracts.Users.Requests;

public sealed record UpdateUserRequest(Guid Id, string FullName, string Email);
