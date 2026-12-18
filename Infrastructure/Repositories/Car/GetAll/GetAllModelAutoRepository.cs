using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetAll;

public class GetAllModelAutoRepository : IGetAllRepository<ModelAuto>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetAllModelAutoRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ModelAuto>> GetAllAsync(CancellationToken token = default)
    {
        var entites = await _context.Models
            .AsNoTracking()
            .OrderBy(e => e.Model)
            .ThenBy(e => e.ManufacturerId)
            .ToListAsync(token);

        return _mapper.Map<List<ModelAuto>>(entites);
    }
}
