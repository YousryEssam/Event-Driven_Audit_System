namespace EventDrivenAuditSystem.Application.Features.Courses.Queries.GetCourseById;

public sealed record GetCourseByIdQuery(Guid Id) : IRequest<CourseDTO?>;
