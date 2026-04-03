namespace EventDrivenAuditSystem.WebApi.Contracts.Enrollments.Requests;

public sealed record CreateEnrollmentRequest(Guid UserId, Guid CourseId, EnrollmentStatus Status);
