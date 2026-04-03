namespace EventDrivenAuditSystem.Application.Features.Courses.Queries.GetCourses;

public sealed class GetCoursesQueryHandler : IRequestHandler<GetCoursesQuery, IReadOnlyList<CourseDTO>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCoursesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<CourseDTO>> Handle(GetCoursesQuery request, CancellationToken cancellationToken)
    {
        var courses = await _unitOfWork.Courses.GetAllAsync(cancellationToken);

        return courses
            .OrderByDescending(x => x.CreatedAt)
            .Select(course => new CourseDTO(course.Id, course.Title, course.Description, course.Price, course.CreatedAt, course.ModifiedAt))
            .ToList();
    }
}
