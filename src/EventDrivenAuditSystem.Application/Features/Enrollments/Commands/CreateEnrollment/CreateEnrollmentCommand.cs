namespace EventDrivenAuditSystem.Application.Features.Enrollments.Commands.CreateEnrollment;

public sealed record CreateEnrollmentCommand(Guid UserId, Guid CourseId, EnrollmentStatus Status) : IRequest<Result<Guid>>;
