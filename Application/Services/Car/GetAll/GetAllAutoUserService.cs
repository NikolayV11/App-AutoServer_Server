using Application.DTOs.Car.Response;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;

namespace Application.Services.Car.GetAll;

internal class GetAllAutoUserService(
    IGetByListRepository<GetAutoUserResponse, Guid> getByList
    ) : IGetTypeNoPagetService<List<GetAutoUserResponse>, Guid>
{
    public async Task<List<GetAutoUserResponse>> GetAsync(Guid value, CancellationToken token)
    {
        return await getByList.GetByListAsync(value, token);
    }
}
