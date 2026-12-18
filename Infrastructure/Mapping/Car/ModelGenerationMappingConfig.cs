using Domain.Models.Car;
using Infrastructure.Entities.Car;
using Mapster;

namespace Infrastructure.Mapping.Car;

public class ModelGenerationMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ModelGeneration, ModelGenerationEntity>()
            .MapWith(m => new ModelGenerationEntity
            {
                Id = m.Id,
                ModelAutoId = m.ModelAutoId,
                Generation = m.Generation,
                StartDate = m.StartDate,
                EndDate = m.EndDate,
            });

        config.NewConfig<ModelGenerationEntity, ModelGeneration>()
            .MapWith(m => ModelGeneration.Create(
                m.Id, m.ModelAutoId,
                m.Generation, m.StartDate, m.EndDate
                ));
    }
}
