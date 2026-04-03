namespace EventDrivenAuditSystem.Application.Features.Enrollments.Commands.UpdateEnrollment;

public sealed class UpdateEnrollmentCommandHandler : IRequestHandler<UpdateEnrollmentCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEnrollmentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _unitOfWork.Enrollments.GetByIdAsync(request.Id, cancellationToken);
        if (enrollment is null)
        {
            return Result.NotFound("Enrollment was not found.");
        }

        var userExists = await _unitOfWork.Users.ExistsAsync(request.UserId, cancellationToken);
        if (!userExists)
        {
            return Result.NotFound("User does not exist.");
        }

        var courseExists = await _unitOfWork.Courses.ExistsAsync(request.CourseId, cancellationToken);
        if (!courseExists)
        {
            return Result.NotFound("Course does not exist.");
        }

        var enrollmentPairChanged = enrollment.UserId != request.UserId || enrollment.CourseId != request.CourseId;
        if (enrollmentPairChanged)
        {
            var alreadyEnrolled = await _unitOfWork.Enrollments
                .IsAlreadyEnrolledAsync(request.UserId, request.CourseId, cancellationToken);

            if (alreadyEnrolled)
            {
                return Result.Conflict("User is already enrolled in this course.");
            }
        }

        enrollment.UserId = request.UserId;
        enrollment.CourseId = request.CourseId;
        enrollment.Status = request.Status;

        _unitOfWork.Enrollments.Update(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
