namespace EventDrivenAuditSystem.Application.Features.Enrollments.Commands.UpdateEnrollment;

public sealed record UpdateEnrollmentCommand(Guid Id, Guid UserId, Guid CourseId, EnrollmentStatus Status) : IRequest<Result>;
