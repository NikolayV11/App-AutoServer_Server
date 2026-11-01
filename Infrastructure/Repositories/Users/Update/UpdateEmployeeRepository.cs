using Domain.Abstractions.Repositories;
using Domain.Models.Users;

namespace Infrastructure.Repositories.Users.Update;

public class UpdateEmployeeRepository : IUpdateRepository<EmployeeProfile>
{
    private readonly AppDbContext _context;
    public UpdateEmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<EmployeeProfile?> UpdateAndResultAsync(EmployeeProfile model)
    {
        var employeeEntity = await _context.Employees.FindAsync(model.Id);
        if(employeeEntity == null) return null;

        employeeEntity.Position = model.Position;
        employeeEntity.Salary = model.Salary;

        return await _context.SaveChangesAsync() > 0 ? model : null;
    }

    public async Task<bool> UpdateAsync(EmployeeProfile model)
    {
        return UpdateAndResultAsync(model) != null;
    }
}
