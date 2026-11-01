using Domain.Abstractions.Repositories;
using Domain.Models.Users;

namespace Infrastructure.Repositories.Users.Update;

public class UpdateAdminRepository : IUpdateRepository<AdminProfile>
{
    private readonly AppDbContext _context;
    public UpdateAdminRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AdminProfile?> UpdateAndResultAsync(AdminProfile model)
    {
        var adminEntity = await _context.Admins.FindAsync(model.Id);
        if (adminEntity == null) return null;

        adminEntity.Department = model.Department;
        adminEntity.Salary = model.Salary;

        return await _context.SaveChangesAsync() > 0 ? model : null;
    }

    public async Task<bool> UpdateAsync(AdminProfile model)
    {
        return await UpdateAndResultAsync(model) != null;
    }
}
