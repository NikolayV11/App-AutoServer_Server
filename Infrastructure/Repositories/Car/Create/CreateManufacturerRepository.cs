using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using MapsterMapper;

namespace Infrastructure.Repositories.Car.Create;

public class CreateManufacturerRepository : ICreateRepository<Manufacturer>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public CreateManufacturerRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Manufacturer?> CreateAndResultAsync(Manufacturer data)
    {
        var entity = _mapper.Map<Manufacturer>(data);

        _context.Add(entity);

        return await _context.SaveChangesAsync() > 0 ? entity : null;
    }

    public async Task<bool> CreateAsync(Manufacturer data)
    {
       return CreateAndResultAsync(data) != null;
    }
}
