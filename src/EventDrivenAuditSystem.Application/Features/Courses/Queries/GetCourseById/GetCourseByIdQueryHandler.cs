namespace EventDrivenAuditSystem.Application.Features.Courses.Queries.GetCourseById;

public sealed class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, CourseDTO?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCourseByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CourseDTO?> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(request.Id, cancellationToken);
        if (course is null)
        {
            return null;
        }

        return new CourseDTO(course.Id, course.Title, course.Description, course.Price, course.CreatedAt, course.ModifiedAt);
    }
}
