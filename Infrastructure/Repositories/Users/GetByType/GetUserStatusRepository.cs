using Domain.Abstractions.Repositories;
using Domain.Models;
using Domain.Models.Users;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users.GetByType;

public class GetUserStatusRepository : IGetNonActiveListRepository<User>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetUserStatusRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<User>> GetNonActiveAsync(Status status, int page = 1, int pageSize = 10)
    {
        if(page < 1) page = 1; 
        if(pageSize < 1) pageSize = 10;
        
        var userEntity = await _context.Users
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(u => u.Status == status)
            .OrderBy(u => u.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return _mapper.Map<List<User>>(userEntity);
    }
}
