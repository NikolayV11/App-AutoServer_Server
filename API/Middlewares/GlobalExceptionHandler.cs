using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace API.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
        )
    {
        // Логирование ошибок
        _logger.LogError(exception, $"Произошло необработанное исключение: {exception.Message}");

        // Распределяем статус-коды в зависимости от типа возникшей ошибки
        var statusCode = exception switch
        {
            DuplicateNameException or AlreadyExistsException => HttpStatusCode.Conflict, // 409 Conflict
            LimitExceededException => HttpStatusCode.UnprocessableEntity, // 422 Unprocessable Entity (или BadRequest 400)
            InvalidOperationException or ArgumentException => HttpStatusCode.BadRequest, // 400 Bad Request
            UnauthorizedAccessException => HttpStatusCode.Unauthorized, // 401 Unauthorized
            KeyNotFoundException => HttpStatusCode.NotFound, // 404 Not Found
            _ => HttpStatusCode.InternalServerError // 500 для непредвиденных системных сбоев
        };

        httpContext.Response.StatusCode = (int)statusCode;
        httpContext.Response.ContentType = "application/json";

        // Формируем стандартизированный RFC 7807 JSON-ответ (ProblemDetails)
        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = statusCode == HttpStatusCode.InternalServerError ? "Внутренняя ошибка сервера" : "Ошибка выполнения запроса",
            Detail = exception.Message,
            Instance = $"{httpContext.Request.Path}{httpContext.Request.QueryString}"
        };

        // Отправляем JSON клиенту
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        // Возвращаем true, сигнализируя конвейеру ASP.NET Core, что ошибка успешно обработана
        return true;
    }
}
