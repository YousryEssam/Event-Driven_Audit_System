namespace EventDrivenAuditSystem.Infrastructure.Persistence.Repositories;

public sealed class EnrollmentRepository : Repository<Enrollment>, IEnrollmentRepository
{
    public EnrollmentRepository(ApplicationDbContext context) : base(context)
    {

    }

    public async Task<bool> IsAlreadyEnrolledAsync(Guid userId, Guid courseId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AsNoTracking()
            .AnyAsync(enrollment => enrollment.UserId == userId && enrollment.CourseId == courseId, cancellationToken);
    }

    public async Task<IEnumerable<Enrollment>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    { 
        return await DbSet
            .AsNoTracking()
            .Where(enrollment => enrollment.UserId == userId)
            .OrderByDescending(enrollment => enrollment.EnrolledAt)
            .ToListAsync(cancellationToken);
    }
}
