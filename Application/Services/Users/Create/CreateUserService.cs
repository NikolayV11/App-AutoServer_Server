using Application.DTOs.Users.Request;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models;
using Domain.Models.Users;
namespace Application.Services.Users.Create;

public class CreateUserService : ICreateService<CreateUserRequest>
{
    private readonly ICreateRepository<User> _create;
    private readonly CreateClientService _createClient;
    private readonly ICreateService<CreateAdminRequest> _createAdmin;
    private readonly IGetSingleByRepository<User, string> _getEmail;
    private readonly IGetCountRepository<UserRole> _countRole;
    private readonly IPasswordHasher _passwordHasher;
    public CreateUserService(
        ICreateRepository<User> create,
        CreateClientService createClient,
        ICreateService<CreateAdminRequest> createAdmin,
        IGetSingleByRepository<User, string> email,  
        IGetCountRepository<UserRole> role, IPasswordHasher hasher)
    {
        _create = create;
        _createClient = createClient;
        _createAdmin = createAdmin;
        _getEmail = email;
        _countRole = role;
        _passwordHasher = hasher;
    }

    public async Task<bool> CreateAsync(CreateUserRequest model)
    {
        var isEmail = await _getEmail.GetSingleByAsync(model.Email) is null;
        if (!isEmail)
            throw new ArgumentException("Email уже занят!");

        var isAdmin = await _countRole.GetCountAsync(UserRole.Admin) == 0;

        UserRole assignedRole = isAdmin ? UserRole.Admin : UserRole.Client;

        var hasedPassword = _passwordHasher.HashPassword(model.Password);

        var user = User.Create(
            Guid.NewGuid(),
            model.FirstName,
            model.LastName,
            model.Email,
            hasedPassword,
            assignedRole,
            DateTime.UtcNow,
            null,
            Status.Active
            );

        var isUserCreate = await _create.CreateAsync( user );

        if (isUserCreate)
        {
           await _createClient.CreateAsync(user.Id);

            if (isAdmin)
                await _createAdmin.CreateAsync(new CreateAdminRequest(user.Id, "System Admin", 1000));
        }

        return isUserCreate;
    }
}
