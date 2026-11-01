using Application.DTOs.Users.Response;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Users;

namespace Application.Services.Users.GetByType;

public class GetByIdUserProfileService : IGetByTypeService<GetUserResponse, Guid>
{
    private readonly IGetSingleByRepository<User, Guid> _getUser;
    public GetByIdUserProfileService(IGetSingleByRepository<User, Guid> getUser)
    {
        _getUser = getUser;
    }

    public async Task<GetUserResponse?> GetByAsync(Guid value)
    {
        var user = await _getUser.GetSingleByAsync(value);
        if(user is null)
            throw new ArgumentException("Пользовотель не найден");

        return new GetUserResponse(user.Id, user.FirstName, user.LastName, user.Email, user.Role);
    }
}
