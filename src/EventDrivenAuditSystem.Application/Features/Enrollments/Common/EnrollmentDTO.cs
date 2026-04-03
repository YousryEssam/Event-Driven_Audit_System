namespace EventDrivenAuditSystem.Application.Features.Enrollments.Common;

public sealed record EnrollmentDTO(
    Guid Id,
    Guid UserId,
    Guid CourseId,
    EnrollmentStatus Status,
    DateTime EnrolledAt,
    DateTime CreatedAt,
    DateTime? ModifiedAt);
