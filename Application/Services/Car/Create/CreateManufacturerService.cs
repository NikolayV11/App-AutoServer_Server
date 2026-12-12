using Application.DTOs.Car.Request;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Car;

namespace Application.Services.Car.Create;

public class CreateManufacturerService : ICreateService<CreateManufacturerRequest>
{
    private readonly ICreateRepository<Manufacturer> _create;
    private readonly IGetSingleByRepository<Manufacturer, string> _getName;

    public CreateManufacturerService(ICreateRepository<Manufacturer> create, IGetSingleByRepository<Manufacturer, string> getName)
    {
        _create = create;
        _getName = getName;
    }

    public async Task<bool> CreateAsync(CreateManufacturerRequest data)
    {
        var entity = await _getName.GetSingleByAsync(data.Name);

        if (entity is not null)
        {
            throw new InvalidOperationException($"Производитель «{data.Name}» уже существует.");
        }

        var isCreated = await _create.CreateAsync(Manufacturer.Create(Guid.NewGuid(), data.Name));

        if (!isCreated)
        {
            throw new Exception("Не удалось сохранить производителя в базу данных.");
        }

        return true;
    }
}
