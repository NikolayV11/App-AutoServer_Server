using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetByType;

public class GetByNameManufacturerRepository : IGetSingleByRepository<Manufacturer, string>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetByNameManufacturerRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Manufacturer?> GetSingleByAsync(string name)
    {
        var entity = await _context.Manufacturers
            .AsNoTracking()
            .FirstOrDefaultAsync(m => EF.Functions.ILike(m.Name, name));

        return entity is null ? null : _mapper.Map<Manufacturer>(entity);
    }
}
