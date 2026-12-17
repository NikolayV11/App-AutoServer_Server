using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using Infrastructure.Entities.Car;
using MapsterMapper;

namespace Infrastructure.Repositories.Car.Create;

public class CreateModelAutoRepository : ICreateRepository<ModelAuto>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapping;
    public CreateModelAutoRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapping = mapper;
    }

    public async Task<ModelAuto?> CreateAndResultAsync(ModelAuto model)
    {
        var entity = _mapping.Map<ModelAutoEntity>(model);

        _context.Models.Add(entity);
        return await _context.SaveChangesAsync() > 0 ? model : null;
    }

    public async Task<bool> CreateAsync(ModelAuto model)
    {
        return await CreateAndResultAsync(model) is null;
    }
}
