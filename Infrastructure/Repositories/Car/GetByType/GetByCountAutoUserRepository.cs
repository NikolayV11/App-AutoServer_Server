using Domain.Abstractions.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetByType;

internal class GetByCountAutoUserRepository : IGetCountRepository<Guid>
{
    private readonly AppDbContext _context;
    public GetByCountAutoUserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> GetCountAsync(Guid date)
    {
        return await _context.AutoUsers.AsNoTracking()
            .CountAsync(e => e.ClientId  == date);
    }
}