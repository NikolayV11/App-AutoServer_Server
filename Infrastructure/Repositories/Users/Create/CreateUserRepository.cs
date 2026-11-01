using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using Infrastructure.Entities.Profiles;

namespace Infrastructure.Repositories.Users;

public class CreateUserRepository : ICreateRepository<User>
{
    private readonly AppDbContext _context;

    public CreateUserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> CreateAndResultAsync(User user)
    {
        _context.Users.Add(new UserEntity
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PasswordHash = user.PasswordHash,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        });

        return await _context.SaveChangesAsync() > 0 ? user : null;
    }

    public async Task<bool> CreateAsync (User user)
    {
        return await CreateAndResultAsync(user) != null;
    }
}
