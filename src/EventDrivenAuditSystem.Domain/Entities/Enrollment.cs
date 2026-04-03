namespace EventDrivenAuditSystem.Domain.Entities;

public class Enrollment : AuditableEntity
{
    // Foreign Keys
    public Guid UserId { get; set; }
    public Guid CourseId { get; set; }
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
