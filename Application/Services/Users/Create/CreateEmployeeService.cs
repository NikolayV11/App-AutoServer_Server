using Application.DTOs.Users.Request;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Users;

namespace Application.Services.Users.Create;

public class CreateEmployeeService : ICreateService<CreateEmployeeRequest>
{
    private readonly ICreateRepository<EmployeeProfile> _create;
    public CreateEmployeeService(ICreateRepository<EmployeeProfile> create)
    {
        _create = create;
    }

    public async Task<bool> CreateAsync(CreateEmployeeRequest data)
    {
        return await _create.CreateAsync(EmployeeProfile.Create(Guid.NewGuid(), data.UserId, data.EmployeePosition, data.Salary));
    }
}
