using Application.DTOs.Users.Response;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Users;

namespace Application.Services.Users.GetByType;

public class GetByIdEmployeeProfileService : IGetByTypeService<GetEmployeeProfilrResponse, Guid>
{
    private readonly IGetSingleByRepository<EmployeeProfile, Guid> _getEmployee;
    public GetByIdEmployeeProfileService(IGetSingleByRepository<EmployeeProfile, Guid> amployee)
    {
        _getEmployee = amployee;
    }

    public async Task<GetEmployeeProfilrResponse?> GetByAsync(Guid value)
    {
        var employee = await _getEmployee.GetSingleByAsync(value);

        if (employee is null)
            throw new ArgumentException("Профиль не найден");

        return new GetEmployeeProfilrResponse(
            employee.Id, employee.UserId, 
            employee.Position, employee.Salary);
    }
}
