namespace EventDrivenAuditSystem.Application.Features.Enrollments.Queries.GetEnrollmentById;

public sealed class GetEnrollmentByIdQueryHandler : IRequestHandler<GetEnrollmentByIdQuery, EnrollmentDTO?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEnrollmentByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<EnrollmentDTO?> Handle(GetEnrollmentByIdQuery request, CancellationToken cancellationToken)
    {
        var enrollment = await _unitOfWork.Enrollments.GetByIdAsync(request.Id, cancellationToken);
        if (enrollment is null)
        {
            return null;
        }

        return new EnrollmentDTO(
            enrollment.Id,
            enrollment.UserId,
            enrollment.CourseId,
            enrollment.Status,
            enrollment.EnrolledAt,
            enrollment.CreatedAt,
            enrollment.ModifiedAt);
    }
}
