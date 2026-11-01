namespace API.Middlewares;

public static class DependencyInjection
{
    public static IServiceCollection AddApiMiddlewares(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
