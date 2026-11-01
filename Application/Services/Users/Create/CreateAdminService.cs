using Application.DTOs.Users.Request;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Users;

namespace Application.Services.Users.Create;

public class CreateAdminService : ICreateService<CreateAdminRequest>
{
    private readonly ICreateRepository<AdminProfile> _ctrate;

    public CreateAdminService(ICreateRepository<AdminProfile> ctrate)
    {
        _ctrate = ctrate;
    }

    public async Task<bool> CreateAsync(CreateAdminRequest data)
    {
        var admin = AdminProfile.Create(
            Guid.NewGuid(),
            data.UserId,
            data.Department,
            data.Salary
            );

        return await _ctrate.CreateAsync( admin );
    }
}
