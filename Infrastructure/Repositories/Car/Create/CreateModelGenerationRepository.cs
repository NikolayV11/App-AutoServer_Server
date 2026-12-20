using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using Infrastructure.Entities.Car;
using MapsterMapper;

namespace Infrastructure.Repositories.Car.Create;

internal class CreateModelGenerationRepository : ICreateRepository<ModelGeneration>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public CreateModelGenerationRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ModelGeneration?> CreateAndResultAsync(ModelGeneration model)
    {
        var entity = _mapper.Map<ModelGenerationEntity>(model);
        _context.Add(entity);

        return await _context.SaveChangesAsync() > 0 ? model : null;
    }

    public async Task<bool> CreateAsync(ModelGeneration model)
    {
        return await CreateAndResultAsync(model) is not null;
    }
}
