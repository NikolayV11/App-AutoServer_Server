using Domain.Abstractions.Repositories;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users.GetByType;

public class GetCountUserStatusRepository : IGetCountRepository<Status>
{
    private readonly AppDbContext _context;
    public GetCountUserStatusRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> GetCountAsync(Status status)
    {
        return await _context.Users.Where(u => u.Status == status).CountAsync();
    }
}
