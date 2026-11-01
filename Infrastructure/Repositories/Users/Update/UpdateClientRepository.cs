using Domain.Abstractions.Repositories;
using Domain.Models.Users;

namespace Infrastructure.Repositories.Users.Update;

public class UpdateClientRepository : IUpdateRepository<ClientProfile>
{
    private readonly AppDbContext _context;
    public UpdateClientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ClientProfile?> UpdateAndResultAsync(ClientProfile model)
    {
        var clientEntity = await _context.Clients.FindAsync(model.Id);
        if (clientEntity == null) return null;

        clientEntity.Discount = model.Discount;

        return await _context.SaveChangesAsync() > 0 ? model : null;
    }

    public async Task<bool> UpdateAsync(ClientProfile model)
    {
        return await UpdateAndResultAsync(model) != null;
    }
}
