using Domain.Models.Users;
using Infrastructure.Entities.Profiles;
using Mapster;


namespace Infrastructure.Mapping.Users;

public class ClientMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ClientEntity, ClientProfile>()
            .MapWith(entity => ClientProfile.Create(
                entity.Id,
                entity.UserId,
                entity.Discount
                ));

        config.NewConfig<ClientProfile, ClientEntity>()
            .MapWith(prof =>
            new ClientEntity() 
            { 
                Id = prof.Id, 
                UserId = prof.UserId,
                Discount = prof.Discount
            });
    }
}
