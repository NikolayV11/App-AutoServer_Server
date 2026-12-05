using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetById;

public class GetByIdManufacturerRepository : IGetSingleByRepository<Manufacturer, Guid>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetByIdManufacturerRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Manufacturer?> GetSingleByAsync(Guid id)
    {
        var entity = await _context.Manufacturers
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        return entity is null ? null : _mapper.Map<Manufacturer>(entity);
    }
}
