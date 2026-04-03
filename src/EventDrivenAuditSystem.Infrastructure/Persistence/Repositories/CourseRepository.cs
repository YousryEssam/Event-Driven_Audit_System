namespace EventDrivenAuditSystem.Infrastructure.Persistence.Repositories;

public sealed class CourseRepository : Repository<Course>, ICourseRepository
{
    public CourseRepository(ApplicationDbContext context) : base(context)
    {

    }
}
