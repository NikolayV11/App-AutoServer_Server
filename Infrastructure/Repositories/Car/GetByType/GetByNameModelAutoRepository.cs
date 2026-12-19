using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetByType;

public class GetByNameModelAutoRepository : IGetSingleByRepository<ModelAuto, string>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetByNameModelAutoRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ModelAuto?> GetSingleByAsync(string value)
    {
        var e = await _context.Models
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Model == value);

        return e is null ? null : _mapper.Map<ModelAuto>(e);
    }
}
