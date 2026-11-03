using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

using API.Abstractions.Services;
using Application.DTOs.Users.Response;

namespace API.Services.Tokens;

public class CookieTokenService : ICookieTokenService
{
    // _httpContextAccessor нужен, чтобы получить доступ к текущему HTTP-запросу и ответу (Cookies)
    private readonly IHttpContextAccessor _httpContextAccessor;
    // _configuration используется для чтения секретных ключей и настроек из файла appsettings.json
    private readonly IConfiguration _configuration;
    // Название куки, в которую мы будем сохранять наш JWT-токен
    private const string TokenCookieName = "jwt_token";

    // Внедряем зависимости через конструктор
    public CookieTokenService(IHttpContextAccessor contextAccessor, IConfiguration configuration)
    {
        _httpContextAccessor = contextAccessor;
        _configuration = configuration;
    }

    public void SetTokenCookie(GetUserResponse user)
    {
        // Получаем текущий контекст запроса. Если его нет (например, вызов вне веб-запроса), выходим
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null) return;

        // ----------------------------------------------------
        // 1) ГЕНЕРАЦИЯ JWT ТОКЕНА
        // ----------------------------------------------------

        // Создаем обработчик, который умеет собирать и валидировать JWT-токены
        var tokenHandler = new JwtSecurityTokenHandler();
        // Превращаем секретную строку ключа из appsettings.json в массив байт для шифрования
        var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);

        // Клеймы (Claims) — это полезные данные о пользователе, которые зашиваются прямо внутрь токена
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // Уникальный ID пользователя
            new Claim(ClaimTypes.Name, user.Email),                  // Email пользователя
            new Claim(ClaimTypes.Role, user.Role.ToString()),        // Роль (например, Admin, Employee, Client)
        };

        // Описываем структуру будущего токена: его данные, время жизни и подпись
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims), // Передаем список клеймов, созданных выше
            Expires = DateTime.UtcNow.AddDays(7), // Токен будет активен ровно 7 дней
            Issuer = _configuration["Jwt:Issuer"], // Кто выпустил токен (наш бэкенд)
            Audience = _configuration["Jwt:Audience"], // Для кого выпущен токен (наш фронтенд)
            // Подписываем токен с помощью секретного ключа и алгоритма HMAC-SHA256 для защиты от подделки
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        // Создаем объект токена на основе дескриптора
        var token = tokenHandler.CreateToken(tokenDescriptor);
        // Превращаем объект токена в финальную длинную строку (состоящую из трех частей через точку)
        var tokenString = tokenHandler.WriteToken(token);

        // ----------------------------------------------------
        // 2) НАСТРОЙКА ПАРАМЕТРОВ БЕЗОПАСНОЙ КУКИ
        // ----------------------------------------------------
        var cookieOptions = new CookieOptions
        {
            // Флаг HttpOnly запрещает доступ к куке через JavaScript на клиенте (защита от XSS-атак)
            HttpOnly = true,
            // Флаг Secure разрешает передачу куки только по зашифрованному HTTPS-соединению
            Secure = true,
            // Режим Strict запрещает браузеру отправлять куку при переходе со сторонних сайтов (защита от CSRF-атак)
            //SameSite = SameSiteMode.Strict,
            SameSite = SameSiteMode.None,
            // Кука автоматически удалится из браузера ровно через 7 дней
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        };

        // ----------------------------------------------------
        // 3) ЗАПИСЬ КУКИ В ОТВЕТ СЕРВЕРА
        // ----------------------------------------------------

        // Добавляем созданную куку в HTTP-ответ. Браузер при получении ответа автоматически сохранит её у себя
        httpContext.Response.Cookies.Append(TokenCookieName, tokenString, cookieOptions);
    }

    public void RemoveTokenCookie()
    {
        // Получаем текущий контекст запроса для удаления куки
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null) return;

        // При удалении куки мы должны передать точно такие же параметры безопасности, с какими она создавалась,
        // чтобы браузер правильно определил и уничтожил нужную запись
        httpContext.Response.Cookies.Delete(TokenCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
<<<<<<< HEAD
            //SameSite = SameSiteMode.Strict
            SameSite = SameSiteMode.None
=======
            SameSite = SameSiteMode.Strict
>>>>>>> 7c4b81844a5cc51bd9753cb9870329eb77507ddd
        });
    }
}
