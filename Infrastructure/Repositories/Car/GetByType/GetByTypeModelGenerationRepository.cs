using Application.DTOs.Car.Request;
using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetByType;

public class GetByTypeModelGenerationRepository : IGetSingleByRepository<ModelGeneration, CreateModelGenerationRequest>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetByTypeModelGenerationRepository(AppDbContext context, IMapper mapper) { 
        _context = context; 
        _mapper = mapper;
    }

    public async Task<ModelGeneration?> GetSingleByAsync(CreateModelGenerationRequest data)
    {
        var e = await _context.ModelGeneration
            .AsNoTracking()
            .FirstOrDefaultAsync(
                e => e.ModelAutoId == data.ModelAutoId && e.Generation == data.Generation);

        return e is null ? null : _mapper.Map<ModelGeneration>(e);
    }
}
