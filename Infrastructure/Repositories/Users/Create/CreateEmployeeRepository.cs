using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using Infrastructure.Entities.Profiles;

namespace Infrastructure.Repositories.Users;

public class CreateEmployeeRepository : ICreateRepository<EmployeeProfile>
{
    private readonly AppDbContext _context;
    public CreateEmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<EmployeeProfile?> CreateAndResultAsync(EmployeeProfile model)
    {
        _context.Employees.Add(new EmloyeeEntity()
        {
            Id = model.Id,
            UserId = model.UserId,
            Position = model.Position,
            Salary = model.Salary,
        });

        return await _context.SaveChangesAsync() > 0 ? model : null;
    }

    public async Task<bool> CreateAsync(EmployeeProfile model)
    {
        return await CreateAndResultAsync(model) != null;
    }
}
