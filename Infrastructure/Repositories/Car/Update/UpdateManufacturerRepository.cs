using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using MapsterMapper;

namespace Infrastructure.Repositories.Car.Update;

public class UpdateManufacturerRepository : IUpdateRepository<Manufacturer>
{
    private readonly AppDbContext _context;

    public UpdateManufacturerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Manufacturer?> UpdateAndResultAsync(Manufacturer data)
    {
        var entity = await _context.Manufacturers.FindAsync(data.Id);
        if (entity is null) return null;

        entity.UpName(data.Name);

        return await _context.SaveChangesAsync() > 0 ? data : null;
    }

    public async Task<bool> UpdateAsync(Manufacturer data)
    {
        return await UpdateAndResultAsync(data) is null;
    }
}
