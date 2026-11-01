using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users;

public class GetByIdUserRepository : IGetSingleByRepository<User, Guid>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public GetByIdUserRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<User?> GetSingleByAsync(Guid id)
    {
        var userEntity = await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        return userEntity == null ? null : _mapper.Map<User>(userEntity);
    }
}
