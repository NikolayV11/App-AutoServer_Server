using Application.DTOs.Car.Request;
using Application.DTOs.Car.Response;
using Application.Services.Car.Create;
using Application.Services.Car.GetAll;
using Application.Services.Car.GetByType;
using Domain.Abstractions.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Services.Car;

public static class CarServicesDependencyInjection
{
    public static IServiceCollection AddCarServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateService<CreateManufacturerRequest>, CreateManufacturerService>();

        services.AddScoped<IGetByTypeService<GetManufacturerRespose, string>, GetByNameManufacturerService>();

        services.AddScoped<IGetAllService<GetManufacturerRespose>, GetAllManufacturerService>();

        services.AddScoped<IGetListNameService<List<GetManufacturerRespose>>, GetListNameManufacturerService>();
        return services;
    }
}
