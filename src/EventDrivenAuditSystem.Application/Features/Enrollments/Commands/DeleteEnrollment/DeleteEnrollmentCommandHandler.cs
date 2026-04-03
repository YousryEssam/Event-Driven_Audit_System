namespace EventDrivenAuditSystem.Application.Features.Enrollments.Commands.DeleteEnrollment;

public sealed class DeleteEnrollmentCommandHandler : IRequestHandler<DeleteEnrollmentCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteEnrollmentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _unitOfWork.Enrollments.GetByIdAsync(request.Id, cancellationToken);
        if (enrollment is null)
        {
            return Result.NotFound("Enrollment was not found.");
        }

        _unitOfWork.Enrollments.Delete(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
