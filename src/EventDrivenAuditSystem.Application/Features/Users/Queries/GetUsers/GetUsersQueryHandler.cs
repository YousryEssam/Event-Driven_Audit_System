namespace EventDrivenAuditSystem.Application.Features.Users.Queries.GetUsers;

public sealed class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, IReadOnlyList<UserDTO>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetUsersQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<UserDTO>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Users.GetAllAsync(cancellationToken);

        return users
            .OrderByDescending(x => x.CreatedAt)
            .Select(user => new UserDTO(user.Id, user.FullName, user.Email, user.CreatedAt, user.ModifiedAt))
            .ToList();
    }
}
