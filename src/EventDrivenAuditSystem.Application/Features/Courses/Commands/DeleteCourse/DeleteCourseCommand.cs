namespace EventDrivenAuditSystem.Application.Features.Courses.Commands.DeleteCourse;

public sealed record DeleteCourseCommand(Guid Id) : IRequest<Result>;
