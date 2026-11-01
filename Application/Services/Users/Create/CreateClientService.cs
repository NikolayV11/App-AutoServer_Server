using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Users;

namespace Application.Services.Users.Create;

public class CreateClientService
{
    private readonly ICreateRepository<ClientProfile> _create;

    public CreateClientService(ICreateRepository<ClientProfile> create)
    {
        _create = create;
    }

    public async Task CreateAsync(Guid userId)
    {
        var client = ClientProfile.Create(
            Guid.NewGuid(),
            userId,
            5);

        await _create.CreateAsync(client);
    }
}
