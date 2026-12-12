using Application.DTOs.Car.Response;
using Domain.Models.Car;
using Infrastructure.Entities.Car;
using Mapster;

namespace Infrastructure.Mapping.Car;

public class ManufactureMapingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ManufacturerEntity, Manufacturer >()
            .MapWith(entity => Manufacturer.Create(
                entity.Id,
                entity.Name
                ));

        config.NewConfig<Manufacturer, ManufacturerEntity>()
            .MapWith(m => ManufacturerEntity.Create(
                m.Id,
                m.Name
                ));

        config.NewConfig<ManufacturerEntity, GetManufacturerRespose>()
            .MapWith(e => new GetManufacturerRespose(e.Id, e.Name));
    }
}
