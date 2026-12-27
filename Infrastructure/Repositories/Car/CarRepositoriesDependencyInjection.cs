using Application.DTOs.Car.Request;
using Application.DTOs.Car.Response;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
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
        services.AddScoped<ICreateRepository<ModelAuto>, CreateModelAutoRepository>();
        services.AddScoped<ICreateRepository<ModelGeneration>, CreateModelGenerationRepository>();
        services.AddScoped<ICreateRepository<Domain.Models.Car.AutoUser>, CreateAutoUserRepository>();

        // Обновление
        services.AddScoped<IUpdateRepository<Manufacturer>, UpdateManufacturerRepository>();

        // Получить все
        services.AddScoped<IGetAllRepository<Manufacturer>, GetAllManufacturerRepository>();
        services.AddScoped<IGetAllRepository<ModelAuto>, GetAllModelAutoRepository>();

        // Получить по Id
        services.AddScoped<IGetSingleByRepository<Manufacturer, Guid>, GetByIdManufacturerRepository>();
        services.AddScoped<IGetByListRepository<ModelAuto, Guid>, GetByListManufacturerModelAutoRepository>();
        services.AddScoped<IGetByListRepository<ModelGeneration, Guid>, GetByIdModelGenerationRepository>();

        // Поиск по типам
        services.AddScoped<IGetSingleByRepository<Manufacturer, string>, GetByNameManufacturerRepository>();
        services.AddScoped<IGetByListRepository<GetManufacturerRespose, string>, GetByListNameManufacturerRepository>();
        services.AddScoped<IGetSingleByRepository<ModelAuto, string>, GetByNameModelAutoRepository>();
        services.AddScoped<IGetSingleByRepository<ModelAuto, CreateModelAutoRequest>, GetByTypeModelAutoRepository>();
        services.AddScoped<IGetSingleByRepository<ModelGeneration, CreateModelGenerationRequest>, GetByTypeModelGenerationRepository>();
        services.AddScoped<IGetByTypeService<AutoUser, AutoUser>, GetByTypeAutoUserRepository>();
        services.AddScoped<IGetBoolRepository<Application.DTOs.Car.Request.CreateAutoUserRequest>, GetByVINAndNumberAutoUserRepository>();
        services.AddScoped<IGetCountRepository<Guid>, GetByCountAutoUserRepository>();
        services.AddScoped<IGetByListRepository<GetAutoUserResponse, Guid >, GetByListAutoUserRepository>();

        return services;
    }
}
