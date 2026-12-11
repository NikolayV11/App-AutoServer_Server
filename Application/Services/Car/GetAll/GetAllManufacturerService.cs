using Application.DTOs.Car.Response;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Car;

namespace Application.Services.Car.GetAll;

public class GetAllManufacturerService : IGetAllService<GetManufacturerRespose>
{
    private readonly IGetAllRepository<Manufacturer> _getAll;

    public GetAllManufacturerService(IGetAllRepository<Manufacturer> getAll)
    {
        _getAll = getAll;
    }

    public async Task<List<GetManufacturerRespose>> GetAllAsync(CancellationToken token = default)
    {
        var result = await _getAll.GetAllAsync(token);

        return result.Select(m => new GetManufacturerRespose(m.Id, m.Name)).ToList();
    }
}
