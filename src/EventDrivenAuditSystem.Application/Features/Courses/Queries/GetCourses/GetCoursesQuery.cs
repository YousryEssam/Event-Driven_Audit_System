namespace EventDrivenAuditSystem.Application.Features.Courses.Queries.GetCourses;

public sealed record GetCoursesQuery : IRequest<IReadOnlyList<CourseDTO>>;
