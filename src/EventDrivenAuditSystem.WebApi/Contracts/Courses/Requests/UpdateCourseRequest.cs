namespace EventDrivenAuditSystem.WebApi.Contracts.Courses.Requests;

public sealed record UpdateCourseRequest(Guid Id, string Title, string Description, decimal Price);
