using Domain.Models.Car;
using Infrastructure.Entities.Car;
using Mapster;

namespace Infrastructure.Mapping.Car;

public class ModelAutoMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ModelAutoEntity, ModelAuto>()
            .MapWith(e => ModelAuto.Create(
                e.Id, e.ManufacturerId,
                e.Model, e.Generation,
                e.StartDate, e.EndDate
                ));

        config.NewConfig<ModelAuto, ModelAutoEntity>()
            .MapWith(m => new ModelAutoEntity
            {
                Id = m.Id,
                ManufacturerId = m.ManufacturerId,
                Model = m.Model,
                Generation = m.Generation,
                StartDate = m.StartDate,
                EndDate = m.EndDate
            });
    }
}
