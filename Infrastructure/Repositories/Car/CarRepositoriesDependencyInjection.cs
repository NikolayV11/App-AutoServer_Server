using Application.DTOs.Car.Response;
using Domain.Abstractions.Repositories;
using Domain.Models.Car;
using Infrastructure.Repositories.Car.Create;
using Infrastructure.Repositories.Car.GetAll;
using Infrastructure.Repositories.Car.GetById;
using Infrastructure.Repositories.Car.GetByType;
using Infrastructure.Repositories.Car.Update;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Repositories.Car;

public static class CarRepositoriesDependencyInjection
{
    public static IServiceCollection AddCarRepositories(this IServiceCollection services)
    {
        // Создание
        services.AddScoped<ICreateRepository<Manufacturer>, CreateManufacturerRepository>();

        // Обновление
        services.AddScoped<IUpdateRepository<Manufacturer>, UpdateManufacturerRepository>();

        // Получить все
        services.AddScoped<IGetAllRepository<Manufacturer>, GetAllManufacturerRepository>();

        // Получить по Id
        services.AddScoped<IGetSingleByRepository<Manufacturer, Guid>, GetByIdManufacturerRepository>();

        // Поиск по типам
        services.AddScoped<IGetSingleByRepository<Manufacturer, string>, GetByNameManufacturerRepository>();
        services.AddScoped<IGetByListRepository<GetManufacturerRespose, string>, GetByListNameManufacturerRepository>();

        return services;
    }
}
