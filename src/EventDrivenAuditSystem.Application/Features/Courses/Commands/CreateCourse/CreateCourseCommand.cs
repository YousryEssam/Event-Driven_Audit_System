namespace EventDrivenAuditSystem.Application.Features.Courses.Commands.CreateCourse;

public sealed record CreateCourseCommand(string Title, string Description, decimal Price) : IRequest<Result<Guid>>;
