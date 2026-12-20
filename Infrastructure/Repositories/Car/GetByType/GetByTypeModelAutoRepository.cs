using Application.DTOs.Car.Request;
using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetByType;

public class GetByTypeModelAutoRepository : IGetSingleByRepository<ModelAuto, CreateModelAutoRequest>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetByTypeModelAutoRepository(AppDbContext context, IMapper mapper) {  
        _context = context; 
        _mapper = mapper;
    }

    public async Task<ModelAuto?> GetSingleByAsync(CreateModelAutoRequest data)
    {
        var e = await _context.Models
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Model == data.Model && e.ManufacturerId == data.ManufacturerId);

        return e is null ? null : _mapper.Map<ModelAuto>(e);
    }
}
