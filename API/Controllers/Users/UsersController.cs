using API.Abstractions.Services;
using Application.DTOs.Users.Request;
using Application.DTOs.Users.Response;
using Domain.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers.Users;

[ApiController]
[Route("api/user")]
public class UsersController : Controller
{
    private readonly IGetByTypeService<GetUserResponse, LoginUserRequest> _loginService;
    private readonly ICreateService<CreateUserRequest> _createUserService;
    private readonly IGetByTypeService<GetUserResponse, Guid> _getUser;
    private readonly ICookieTokenService _cookieTokenService;

    public UsersController(
        IGetByTypeService<GetUserResponse, LoginUserRequest> loginService,
        IGetByTypeService<GetUserResponse, Guid> getUser,
        ICreateService<CreateUserRequest> createUserService, ICookieTokenService cookieTokenService
        )
    {
        _loginService = loginService;
        _getUser = getUser;
        _createUserService = createUserService;
        _cookieTokenService = cookieTokenService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] CreateUserRequest request)
    {
        try
        {
            var isCreated = await _createUserService.CreateAsync(request);
            if (!isCreated)
                return StatusCode(500, new { error = "Не удалось создать пользователя." });

            return Ok(new { message = "Регистрация успешно завершена" });
        } catch(ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginUserRequest request)
    {
        try
        {
            var userResponse = await _loginService.GetByAsync(request);
            if (userResponse is null)
                return BadRequest(new { error = "Неверный логин или пароль." });

            _cookieTokenService.SetTokenCookie(userResponse);

            return Ok(userResponse);
        } catch(ArgumentException ex)
        {
            return BadRequest(new {error = ex.Message});
        }
    }

    [HttpGet("auth")]
    [Authorize]
    public async Task<IActionResult> Auth()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userId is null)
            return Unauthorized(new { message = "Не удалось определить пользователя из сессии" });

        var user = await _getUser.GetByAsync(Guid.Parse(userId));

        if(user is null)
            return Unauthorized(new { message = "Профиль пользователя не найден в базе данных" });

        _cookieTokenService.SetTokenCookie(user);
        
        return Ok(user);
    }

    [HttpPost("logout")]
    //[Authorize]
    public IActionResult Logout()
    {
        _cookieTokenService.RemoveTokenCookie();
        return Ok(new {message = "Вы успешно вышли."});
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult GetMe()
    {
        // Извлекаем истинные данные, которые сервер сам расшифровал из проверенного токена
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var email = User.Identity?.Name;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        // Критическая проверка: если токен валиден, но пуст (например, поврежден при генерации)
        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(role))
        {
            _cookieTokenService.RemoveTokenCookie(); // Стираем плохую куку
            return Unauthorized(new { error = "Некорректная сессия. Пожалуйста, войдите снова." });
        }

        // Возвращаем чистые, проверенные сервером данные для синхронизации стейта в React
        return Ok(new
        {
            Id = userId,
            Email = email,
            Role = role
        });
    }
}
