namespace EventDrivenAuditSystem.Application.Features.Enrollments.Commands.DeleteEnrollment;

public sealed record DeleteEnrollmentCommand(Guid Id) : IRequest<Result>;
