using Application.DTOs.Users.Response;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Users;

namespace Application.Services.Users.GetByType;

public class GetByIdClientProfileService : IGetByTypeService<GetClientProfileResponse, Guid>
{
    private readonly IGetSingleByRepository<ClientProfile, Guid> _clientProfile;

    public GetByIdClientProfileService(IGetSingleByRepository<ClientProfile, Guid> clientProfile)
    {
        _clientProfile = clientProfile;
    }

    public async Task<GetClientProfileResponse?> GetByAsync(Guid value)
    {
        var client = await _clientProfile.GetSingleByAsync(value);
        if (client is null)
            throw new ArgumentException("Профиль не найден");

        return new GetClientProfileResponse(client.Id, client.Discount);
    }
}
