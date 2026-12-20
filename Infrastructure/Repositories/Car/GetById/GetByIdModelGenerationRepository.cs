using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetById;

public class GetByIdModelGenerationRepository : IGetByListRepository<ModelGeneration, Guid>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetByIdModelGenerationRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ModelGeneration>> GetByListAsync(Guid value, CancellationToken token)
    {
        var e = await _context.ModelGeneration
            .AsNoTracking()
            .Where(e => e.ModelAutoId == value)
            .OrderBy(e => e.Generation)
            .ToArrayAsync(token);

        return _mapper.Map<List<ModelGeneration>>(e);
    }
}
