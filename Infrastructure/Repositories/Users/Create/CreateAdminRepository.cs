using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using Infrastructure.Entities.Profiles;
using MapsterMapper;
namespace Infrastructure.Repositories.Users.Create;

public class CreateAdminRepository : ICreateRepository<AdminProfile>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public CreateAdminRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<AdminProfile?> CreateAndResultAsync(AdminProfile model)
    {
        var adminEntity = _mapper.Map<AdminEntity>(model);

        _context.Add(adminEntity);

        return await _context.SaveChangesAsync() > 0 ? model : null;
    }

    public async Task<bool> CreateAsync(AdminProfile model)
    {
        return await CreateAndResultAsync(model) != null;
    }
}
