using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using Infrastructure.Entities.Profiles;

namespace Infrastructure.Repositories.Users;

public class CreateClientRepository : ICreateRepository<ClientProfile>
{
    private readonly AppDbContext _context;
    public CreateClientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ClientProfile?> CreateAndResultAsync(ClientProfile client)
    {
        _context.Clients.Add(new ClientEntity() { 
            Id = client.Id , UserId = client.UserId, 
            Discount = client.Discount});

        return await _context.SaveChangesAsync() > 0 ? client : null;
    }

    public async Task<bool> CreateAsync(ClientProfile client)
    {
        return await CreateAndResultAsync(client) != null;
    }
}
