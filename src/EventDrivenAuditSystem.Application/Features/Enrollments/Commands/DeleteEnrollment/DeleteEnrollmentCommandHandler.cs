namespace EventDrivenAuditSystem.Application.Features.Enrollments.Commands.DeleteEnrollment;

public sealed class DeleteEnrollmentCommandHandler : IRequestHandler<DeleteEnrollmentCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteEnrollmentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteEnrollmentCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _unitOfWork.Enrollments.GetByIdAsync(request.Id, cancellationToken);
        if (enrollment is null)
        {
            return false;
        }

        _unitOfWork.Enrollments.Delete(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
