using Application.DTOs.Car.Response;
using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetByType;

public class GetByListNameManufacturerRepository : IGetByListRepository<GetManufacturerRespose, string>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetByListNameManufacturerRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<GetManufacturerRespose>> GetByListAsync(string name, CancellationToken token = default)
    {
        var entityes = await _context.Manufacturers
            .AsNoTracking()
            .Where(m => 
                EF.Functions.ILike(m.Name, $"%{name}%"))
            .ToListAsync(token);

        return _mapper.Map<List<GetManufacturerRespose>>(entityes);
    }
}
