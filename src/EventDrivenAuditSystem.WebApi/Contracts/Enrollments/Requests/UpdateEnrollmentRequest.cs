namespace EventDrivenAuditSystem.WebApi.Contracts.Enrollments.Requests;

public sealed record UpdateEnrollmentRequest(Guid Id, Guid UserId, Guid CourseId, EnrollmentStatus Status);
