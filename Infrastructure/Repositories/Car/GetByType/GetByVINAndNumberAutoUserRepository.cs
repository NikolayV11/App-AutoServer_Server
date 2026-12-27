using Application.DTOs.Car.Request;
using Domain.Abstractions.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetByType;

internal class GetByVINAndNumberAutoUserRepository : IGetBoolRepository<CreateAutoUserRequest>
{
    private readonly AppDbContext _context;

    public GetByVINAndNumberAutoUserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool > ExistsAsync(CreateAutoUserRequest date)
    {
        return await _context.AutoUsers
            .AsNoTracking()
            .AnyAsync(e => e.VIN == date.VIN && e.NumberAuto == date.NumberAuto);
    }
}
