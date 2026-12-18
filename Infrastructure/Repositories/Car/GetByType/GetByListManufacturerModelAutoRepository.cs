using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetByType;

internal class GetByListManufacturerModelAutoRepository : IGetByListRepository<ModelAuto, Guid>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetByListManufacturerModelAutoRepository(AppDbContext context, IMapper mapper) {
        _context = context; 
        _mapper = mapper;
    }

    public async Task<List<ModelAuto>> GetByListAsync(Guid value, CancellationToken token)
    {
        var result = await _context.Models
            .AsNoTracking()
            .Where(x => x.ManufacturerId == value)
            .OrderBy(e => e.Model)
            .ToArrayAsync(token);

        return _mapper.Map<List<ModelAuto>>(result);
    }
}
