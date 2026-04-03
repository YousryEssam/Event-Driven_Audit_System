namespace EventDrivenAuditSystem.Application.Features.Users.Common;

public sealed record UserDTO(
    Guid Id, 
    string FullName, 
    string Email, 
    DateTime CreatedAt, 
    DateTime? ModifiedAt);
