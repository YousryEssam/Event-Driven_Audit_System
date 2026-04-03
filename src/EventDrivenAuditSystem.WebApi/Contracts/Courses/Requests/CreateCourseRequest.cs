namespace EventDrivenAuditSystem.WebApi.Contracts.Courses.Requests;

public sealed record CreateCourseRequest(string Title, string Description, decimal Price);
