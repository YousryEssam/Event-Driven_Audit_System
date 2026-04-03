namespace EventDrivenAuditSystem.Application.Features.Courses.Commands.UpdateCourse;

public sealed record UpdateCourseCommand(Guid Id, string Title, string Description, decimal Price) : IRequest<Result>;
