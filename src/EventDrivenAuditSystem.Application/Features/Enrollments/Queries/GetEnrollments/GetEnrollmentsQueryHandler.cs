namespace EventDrivenAuditSystem.Application.Features.Enrollments.Queries.GetEnrollments;

public sealed class GetEnrollmentsQueryHandler : IRequestHandler<GetEnrollmentsQuery, IReadOnlyList<EnrollmentDTO>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEnrollmentsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<EnrollmentDTO>> Handle(GetEnrollmentsQuery request, CancellationToken cancellationToken)
    {
        var enrollments = await _unitOfWork.Enrollments.GetAllAsync(cancellationToken);

        return enrollments
            .OrderByDescending(x => x.EnrolledAt)
            .Select(enrollment => new EnrollmentDTO(
                enrollment.Id,
                enrollment.UserId,
                enrollment.CourseId,
                enrollment.Status,
                enrollment.EnrolledAt,
                enrollment.CreatedAt,
                enrollment.ModifiedAt))
            .ToList();
    }
}
