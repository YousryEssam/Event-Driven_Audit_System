namespace EventDrivenAuditSystem.Application.Features.Enrollments.Commands.CreateEnrollment;

public sealed class CreateEnrollmentCommandHandler : IRequestHandler<CreateEnrollmentCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditLogEventQueue _auditQueue;

    public CreateEnrollmentCommandHandler(IUnitOfWork unitOfWork, IAuditLogEventQueue auditQueue)
    {
        _unitOfWork = unitOfWork;
        _auditQueue = auditQueue;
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

        var enrolledAt = DateTime.UtcNow;

        var enrollment = new Enrollment
        {
            UserId = request.UserId,
            CourseId = request.CourseId,
            Status = request.Status,
            EnrolledAt = enrolledAt
        };

        await _unitOfWork.Enrollments.AddAsync(enrollment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _auditQueue.Enqueue(new AuditLogEvent(
            request.UserId,
            enrollment.Id,
            AuditActions.Enrollment.Enroll,
            nameof(Enrollment),
            DateTime.UtcNow,
            JsonSerializer.Serialize(new
            {
                request.CourseId,
                request.Status,
                EnrolledAt = enrolledAt
            })));

        return enrollment.Id;
    }
}
