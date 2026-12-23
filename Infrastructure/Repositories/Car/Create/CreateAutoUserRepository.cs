using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using Infrastructure.Entities.Car;
using MapsterMapper;

namespace Infrastructure.Repositories.Car.Create;

public class CreateAutoUserRepository : ICreateRepository<AutoUser>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public CreateAutoUserRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<AutoUser?> CreateAndResultAsync(AutoUser model)
    {
        var enttity = _mapper.Map<AutoUserEntity>(model);

        _context.AutoUsers.Add(enttity);
        return await _context.SaveChangesAsync() > 0 ? model : null;
    }

    public async Task<bool> CreateAsync(AutoUser model)
    {
        return await CreateAndResultAsync(model) is not null;
    }
}
