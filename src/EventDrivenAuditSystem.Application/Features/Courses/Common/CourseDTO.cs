namespace EventDrivenAuditSystem.Application.Features.Courses.Common;

public sealed record CourseDTO(
    Guid Id,
    string Title,
    string Description,
    decimal Price,
    DateTime CreatedAt,
    DateTime? ModifiedAt);
