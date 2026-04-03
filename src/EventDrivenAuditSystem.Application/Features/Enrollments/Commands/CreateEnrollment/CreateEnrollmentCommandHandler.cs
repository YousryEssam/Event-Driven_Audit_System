namespace EventDrivenAuditSystem.Application.Features.Enrollments.Commands.CreateEnrollment;

public sealed class CreateEnrollmentCommandHandler : IRequestHandler<CreateEnrollmentCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateEnrollmentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var userExists = await _unitOfWork.Users.ExistsAsync(request.UserId, cancellationToken);
        if (!userExists)
        {
            throw new ValidationException("User does not exist.");
        }

        var courseExists = await _unitOfWork.Courses.ExistsAsync(request.CourseId, cancellationToken);
        if (!courseExists)
        {
            throw new ValidationException("Course does not exist.");
        }

        var alreadyEnrolled = await _unitOfWork.Enrollments
            .IsAlreadyEnrolledAsync(request.UserId, request.CourseId, cancellationToken);

        if (alreadyEnrolled)
        {
            throw new ValidationException("User is already enrolled in this course.");
        }

        var enrollment = new Enrollment
        {
            UserId = request.UserId,
            CourseId = request.CourseId,
            Status = request.Status,
            EnrolledAt = DateTime.UtcNow
        };

        await _unitOfWork.Enrollments.AddAsync(enrollment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return enrollment.Id;
    }
}
