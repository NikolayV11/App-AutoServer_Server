using Application.DTOs.Users.Request;
using Application.DTOs.Users.Response;
using Application.Services.Users.Create;
using Application.Services.Users.GetByType;
using Domain.Abstractions.Services;
using Infrastructure.Repositories.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Services.Users;

public static class UserServicesDependencyInjection
{
    public static IServiceCollection AddUserServices(this IServiceCollection services)
    {
        // Create User
        services.AddScoped<ICreateService<CreateUserRequest>, CreateUserService>();
        services.AddScoped<CreateClientService>();
        services.AddScoped<ICreateService<CreateAdminRequest>, CreateAdminService>();
        services.AddScoped<ICreateService<CreateEmployeeRequest>,  CreateEmployeeService>();

        services.AddScoped<IGetByTypeService<GetUserResponse, LoginUserRequest>, LogingUserService>();
        services.AddScoped<IGetByTypeService<GetUserResponse, Guid>, GetByIdUserProfileService>();

        // возвращение профилей
        services.AddScoped<IGetByTypeService<GetClientProfileResponse, Guid>, GetByIdClientProfileService>();
        services.AddScoped<IGetByTypeService<GetAdminProfileRespose, Guid>, GetByIdAdminProfileService>();
        services.AddScoped<IGetByTypeService<GetEmployeeProfilrResponse, Guid>, GetByIdEmployeeProfileService>();

        services.AddScoped<IPasswordHasher, PasswordHasher>();
        return services;
    }
}
