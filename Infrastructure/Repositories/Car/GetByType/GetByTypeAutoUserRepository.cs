using Application.DTOs.Car.Request;
using Domain.Abstractions.Services;
using Domain.Models.Car;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetByType;

internal class GetByTypeAutoUserRepository : IGetByTypeService<Domain.Models.Car.AutoUser, Application.DTOs.Car.Request.CreateAutoUserRequest>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetByTypeAutoUserRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Domain.Models.Car.AutoUser?> GetByAsync(Application.DTOs.Car.Request.CreateAutoUserRequest value)
    {
        var entity = await _context.AutoUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.ClientId == value.ClientId && e.VIN == value.VIN);

        return entity is null ? null : _mapper.Map<Domain.Models.Car.AutoUser>(entity);
    }
}
