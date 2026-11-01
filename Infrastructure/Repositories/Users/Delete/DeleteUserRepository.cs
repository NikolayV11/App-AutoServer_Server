using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using Domain.Models;

namespace Infrastructure.Repositories.Users.Delete;

public class DeleteUserRepository : IDeleteRepository<User>
{
    private readonly AppDbContext _context;
    
    public DeleteUserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var userEntity = await _context.Users.FindAsync(id);
        if (userEntity == null) return false;

        userEntity.Status = Status.Deleted;
        userEntity.DeletedAt = DateTime.UtcNow;

        return await _context.SaveChangesAsync() > 0;
    }
}
