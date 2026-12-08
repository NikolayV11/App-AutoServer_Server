using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models;
using Domain.Models.Users;
using Infrastructure.Repositories.Users;
using Infrastructure.Repositories.Users.Create;
using Infrastructure.Repositories.Users.GetAll;
using Infrastructure.Repositories.Users.GetById;
using Infrastructure.Repositories.Users.GetByType;
using Infrastructure.Repositories.Users.Update;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Repositories.Users;

public static class UserRepositoriesDependencyInjection
{
    public static IServiceCollection AddUserRepositories(this IServiceCollection services)
    {
        // Создание профилей
        services.AddScoped<ICreateRepository<User>, CreateUserRepository>();
        services.AddScoped<ICreateRepository<ClientProfile>, CreateClientRepository>();
        services.AddScoped<ICreateRepository<EmployeeProfile>, CreateEmployeeRepository>();
        services.AddScoped<ICreateRepository<AdminProfile>, CreateAdminRepository>();

        // Обновление профиля
        services.AddScoped<IUpdateRepository<User>, UpdateUserRepository>();
        services.AddScoped<IUpdateRoleRepository<User>, UpdateUserRoleRepository>();
        services.AddScoped<IUpdateRepository<ClientProfile>, UpdateClientRepository>();
        services.AddScoped<IUpdateRepository<EmployeeProfile>, UpdateEmployeeRepository>();
        services.AddScoped<IUpdateRepository<AdminProfile>, UpdateAdminRepository>();

        // Поиск профиля по ID
        services.AddScoped<IGetSingleByRepository<User, Guid>, GetByIdUserRepository>();
        services.AddScoped<IGetSingleByRepository<ClientProfile, Guid>, GetByIdClientRepository>();
        services.AddScoped<IGetSingleByRepository<EmployeeProfile, Guid>, GetByIdEmployeeRepository>();
        services.AddScoped<IGetSingleByRepository<AdminProfile, Guid>, GetByIdAdminRepository>();

        // Возвращение всех профилей по страницам
        services.AddScoped<IGetAllPagetRepository<User>, GetAllUserRepository>();
        services.AddScoped<IGetAllPagetRepository<ClientProfile>, GetAllClientRepository>();
        services.AddScoped<IGetAllPagetRepository<EmployeeProfile>, GetAllEmployeeRepository>();
        services.AddScoped<IGetAllPagetRepository<AdminProfile>, GetAllAdminRepository>();

        // Возвращение по полям пользователей
        services.AddScoped<IGetSingleByRepository<User, string>, GetByEmailUserRepository>();
        services.AddScoped<IGetListByPagetRepository<User, UserRole>, GetByRoleUserRepository>();

        // возврат численности
        services.AddScoped<IGetCountRepository<UserRole>, GetCountUsersRoleRepository>();
        services.AddScoped<IGetCountRepository<Status>, GetCountUserStatusRepository>();

        services.AddScoped<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
