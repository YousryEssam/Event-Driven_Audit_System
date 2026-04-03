namespace EventDrivenAuditSystem.Application.Features.Courses.Commands.DeleteCourse;

public sealed class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCourseCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(request.Id, cancellationToken);
        if (course is null)
        {
            return false;
        }

        _unitOfWork.Courses.Delete(course);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
