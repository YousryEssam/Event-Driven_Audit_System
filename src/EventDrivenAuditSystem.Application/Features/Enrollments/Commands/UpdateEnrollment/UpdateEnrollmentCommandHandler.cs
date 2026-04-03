namespace EventDrivenAuditSystem.Application.Features.Enrollments.Commands.UpdateEnrollment;

public sealed class UpdateEnrollmentCommandHandler : IRequestHandler<UpdateEnrollmentCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEnrollmentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _unitOfWork.Enrollments.GetByIdAsync(request.Id, cancellationToken);
        if (enrollment is null)
        {
            return false;
        }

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

        var enrollmentPairChanged = enrollment.UserId != request.UserId || enrollment.CourseId != request.CourseId;
        if (enrollmentPairChanged)
        {
            var alreadyEnrolled = await _unitOfWork.Enrollments
                .IsAlreadyEnrolledAsync(request.UserId, request.CourseId, cancellationToken);

            if (alreadyEnrolled)
            {
                throw new ValidationException("User is already enrolled in this course.");
            }
        }

        enrollment.UserId = request.UserId;
        enrollment.CourseId = request.CourseId;
        enrollment.Status = request.Status;

        _unitOfWork.Enrollments.Update(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
