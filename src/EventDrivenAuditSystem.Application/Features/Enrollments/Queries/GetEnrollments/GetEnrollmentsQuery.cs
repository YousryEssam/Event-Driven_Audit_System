namespace EventDrivenAuditSystem.Application.Features.Enrollments.Queries.GetEnrollments;

public sealed record GetEnrollmentsQuery : IRequest<IReadOnlyList<EnrollmentDTO>>;
