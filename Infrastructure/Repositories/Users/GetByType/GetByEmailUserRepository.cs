using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users.GetByType;

public class GetByEmailUserRepository : IGetSingleByRepository<User, string>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public GetByEmailUserRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<User?> GetSingleByAsync(string email)
    {
        var userEntity = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email);

        return userEntity == null ? null : _mapper.Map<User>(userEntity);
    }
}
