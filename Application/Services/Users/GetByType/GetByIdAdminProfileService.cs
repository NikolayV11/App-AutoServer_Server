using Application.DTOs.Users.Response;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Users;

namespace Application.Services.Users.GetByType;

public class GetByIdAdminProfileService : IGetByTypeService<GetAdminProfileRespose, Guid>
{
    private readonly IGetSingleByRepository<AdminProfile, Guid> _getAdmin;

    public GetByIdAdminProfileService(IGetSingleByRepository<AdminProfile, Guid> getAdmin)
    {
        _getAdmin = getAdmin;
    }

    public async Task<GetAdminProfileRespose?> GetByAsync(Guid value)
    {
        var admin = await _getAdmin.GetSingleByAsync(value);
        if (admin is null)
            throw new AggregateException("Профиль не найден");

        return new GetAdminProfileRespose(admin.Id, admin.UserId, admin.Department, admin.Salary);
    }
}
