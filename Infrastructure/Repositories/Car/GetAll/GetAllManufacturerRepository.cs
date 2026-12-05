using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetAll;

public class GetAllManufacturerRepository : IGetAllRepository<Manufacturer>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetAllManufacturerRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<Manufacturer>> GetAllAsync(CancellationToken token)
    {
        

        var entity = await _context.Manufacturers
            .AsNoTracking()
            .OrderBy(e => e.Name)
            .ThenBy(e => e.Id)
            .ToListAsync(token);

        return _mapper.Map<List<Manufacturer>>(entity);
    }
}
