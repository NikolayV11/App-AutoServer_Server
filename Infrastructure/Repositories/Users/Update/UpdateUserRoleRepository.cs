using Domain.Abstractions.Repositories;
using Domain.Models.Users;

namespace Infrastructure.Repositories.Users.Update;

public class UpdateUserRoleRepository : IUpdateRoleRepository<User>
{
    private readonly AppDbContext _context;
    public UpdateUserRoleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> UpdateAndResultAsync(User model)
    {
        var userEntity = await _context.Users.FindAsync(model.Id);
        if(userEntity == null) return null;

        userEntity.Role = model.Role;

        return await _context.SaveChangesAsync() > 0 ? model : null;
    }

    public async Task<bool> UpdateAsync(User model)
    {
        return await UpdateAndResultAsync(model) != null;
    }
}
