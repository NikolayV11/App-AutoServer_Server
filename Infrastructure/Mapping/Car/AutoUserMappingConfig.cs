using Application.DTOs.Car.Request;
using Domain.Models.Car;
using Infrastructure.Entities.Car;
using Mapster;

namespace Infrastructure.Mapping.Car;

public class AutoUserMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<AutoUserEntity, Domain.Models.Car.AutoUser>()
            .MapWith(e => Domain.Models.Car.AutoUser.Create(
                e.Id, e.ClientId, e.ModelGenerationId,
                e.VIN, e.Color, e.NumberAuto,
                e.CarBodyType, e.Region
                ));

        config.NewConfig<Domain.Models.Car.AutoUser, AutoUserEntity>()
            .MapWith(e => new AutoUserEntity()
            {
                Id = e.Id,
                ClientId = e.ClientId,
                ModelGenerationId = e.ModelGenerationId,
                VIN = e.VIN,
                Color = e.Color,
                NumberAuto = e.NumberAuto,
                CarBodyType = e.CarBodyType,
                Region = e.Region
            });

        config.NewConfig<AutoUserEntity, Application.DTOs.Car.Request.CreateAutoUserRequest>()
            .MapWith(e => new Application.DTOs.Car.Request.CreateAutoUserRequest(
                e.ClientId, e.ModelGenerationId, 
                e.VIN, e.Color, e.NumberAuto, 
                e.CarBodyType, e.Region
                ));
    }
}
