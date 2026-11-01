using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users;

public class GetByIdClientRepository : IGetSingleByRepository<ClientProfile, Guid>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public GetByIdClientRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ClientProfile?> GetSingleByAsync(Guid id)
    {
        var clientEntity = await _context.Clients.AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId  == id);

        if (clientEntity == null)
            return null;

        return _mapper.Map<ClientProfile>(clientEntity);
    }
}
