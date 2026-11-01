using API.Abstractions.Services;
using API.Abstractions.Services.Failes;
using API.Services.Failes;
using API.Services.Tokens;
using Application.DTOs.Failes.Request;

namespace API.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        // Регистрируем сервис управления токенами в куках
        services.AddScoped<ICookieTokenService, CookieTokenService>();

        services.AddScoped<IUploadFaileService<UploadPublicFaileRequest>, UploadPublicFaileService>();
        services.AddScoped<IUploadFaileService<UploadPrivateFaileRequest>, UploadPrivateFaileService>();
        return services;
    }
}
