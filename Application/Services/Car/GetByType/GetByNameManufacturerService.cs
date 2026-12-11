using Application.DTOs.Car.Response;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Car;

namespace Application.Services.Car.GetByType;

public class GetByNameManufacturerService : IGetByTypeService<GetManufacturerRespose, string>
{
    private readonly IGetSingleByRepository<Manufacturer, string> _getName;
    public GetByNameManufacturerService(IGetSingleByRepository<Manufacturer, string> getName)
    {
        _getName = getName;
    }

    public async Task<GetManufacturerRespose?> GetByAsync(string value)
    {
        var model = await _getName.GetSingleByAsync(value);
        Console.WriteLine(value);
        if (model is not null)
            return new GetManufacturerRespose(model.Id, model.Name);
        return null;
    }
}
