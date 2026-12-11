using Application.Services.Car;
using Application.Services.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddUserServices();
        services.AddCarServices();
        return services;
    }
}
