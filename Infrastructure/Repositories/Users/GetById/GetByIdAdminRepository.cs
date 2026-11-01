using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users.GetById;

public class GetByIdAdminRepository : IGetSingleByRepository<AdminProfile, Guid>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public GetByIdAdminRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<AdminProfile?> GetSingleByAsync(Guid id)
    {
        var adminEntity = await _context.Admins.AsNoTracking()
            .FirstOrDefaultAsync(a => a.UserId == id);

        return adminEntity == null ? null : _mapper.Map<AdminProfile>(adminEntity);
    }
}
