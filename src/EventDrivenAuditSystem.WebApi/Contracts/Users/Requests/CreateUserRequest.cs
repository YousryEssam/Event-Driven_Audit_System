namespace EventDrivenAuditSystem.WebApi.Contracts.Users.Requests;

public sealed record CreateUserRequest(string FullName, string Email);
