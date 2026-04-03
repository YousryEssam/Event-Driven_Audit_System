namespace EventDrivenAuditSystem.Application.Features.Enrollments.Queries.GetEnrollmentById;

public sealed record GetEnrollmentByIdQuery(Guid Id) : IRequest<EnrollmentDTO?>;
