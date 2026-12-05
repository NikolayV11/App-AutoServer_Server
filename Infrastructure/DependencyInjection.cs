using Infrastructure.Repositories.Car;
using Infrastructure.Repositories.Users;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // НАЧАЛО ИЗМЕНЕНИЙ: Настройка Mapster со сканированием конфигураций
        var config = TypeAdapterConfig.GlobalSettings;

        // Сканируем текущую сборку (Infrastructure) на наличие классов IRegister
        config.Scan(Assembly.GetExecutingAssembly());

        // Если доменные модели или другие DTO лежат в других проектах (например, Domain или Application), 
        // добавьте их сборки тоже, если там есть логика маппинга:
        // config.Scan(typeof(Domain.Models.Users.User).Assembly);

        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();
        services.AddUserRepositories();
        services.AddCarRepositories();

        return services;
    }
}
