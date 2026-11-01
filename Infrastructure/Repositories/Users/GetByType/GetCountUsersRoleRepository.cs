using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users.GetByType;

public class GetCountUsersRoleRepository : IGetCountRepository<UserRole>
{
    private readonly AppDbContext _context;

    public GetCountUsersRoleRepository(AppDbContext context)
    {  _context = context; }

    public async Task<int> GetCountAsync(UserRole date)
    {
        return await _context.Users
            .Where(u => u.Role == date).CountAsync();
    }
}
