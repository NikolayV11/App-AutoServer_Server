using Domain.Models.Users;
using Infrastructure.Entities.Profiles;
using Mapster;

namespace Infrastructure.Mapping.Users;

public class UserMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<UserEntity, User>()
            .MapWith(src => User.Create(
                src.Id,
                src.FirstName,
                src.LastName,
                src.Email,
                src.PasswordHash,
                src.Role,
                src.CreatedAt,
                src.DeletedAt,
                src.Status));

        config.NewConfig<User, UserEntity>();
    }
}
