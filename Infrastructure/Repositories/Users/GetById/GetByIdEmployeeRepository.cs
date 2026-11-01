using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users.GetById;

partial class GetByIdEmployeeRepository : IGetSingleByRepository<EmployeeProfile, Guid>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public GetByIdEmployeeRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<EmployeeProfile?> GetSingleByAsync(Guid id)
    {
        var employeeEntity = await _context.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.UserId  == id);

        return employeeEntity == null ? null : _mapper.Map<EmployeeProfile>(employeeEntity);
    }
}
