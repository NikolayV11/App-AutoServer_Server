using API.Abstractions.Services.Failes;
using Application.DTOs.Failes.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace API.Controllers.Files;

[ApiController]
[Route("api/upload")]
[Authorize] // Доступ только для авторизованных пользователей
public class UploadController : ControllerBase
{
    private readonly IUploadFaileService<UploadPublicFaileRequest> _publicUploadService;
    private readonly IUploadFaileService<UploadPrivateFaileRequest> _privateUploadService;

    public UploadController(
        IUploadFaileService<UploadPublicFaileRequest> publicUploadService,
        IUploadFaileService<UploadPrivateFaileRequest> privateUploadService)
    {
        _publicUploadService = publicUploadService;
        _privateUploadService = privateUploadService;
    }

    /// <summary>
    /// Загрузка ПУБЛИЧНОГО файла (например, аватарка).
    /// POST /api/upload/public?subFolder=avatars
    /// </summary>
    [HttpPost("public")]
    public async Task<IActionResult> UploadPublicFile(IFormFile file, [FromQuery] string subFolder = "")
    {
        try
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdStr, out var userId))
            {
                return Unauthorized(new { error = "Пользователь не идентифицирован или ID некорректен." });
            }

            var request = new UploadPublicFaileRequest(userId, subFolder);
            var relativeUrl = await _publicUploadService.UploadFaileAsync(file, request);

            return Ok(new { url = relativeUrl, message = "Публичный файл успешно загружен." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Загрузка ПРИВАТНОГО файла (например, отчеты). Доступно только Администраторам.
    /// POST /api/upload/private?subFolder=reports
    /// </summary>
    [HttpPost("private")]
    [Authorize(Roles = "Admin")] // Ограничение роли на уровне эндпоинта
    public async Task<IActionResult> UploadPrivateFile(IFormFile file, [FromQuery] string subFolder = "")
    {
        try
        {
            var request = new UploadPrivateFaileRequest(subFolder);
            var filePath = await _privateUploadService.UploadFaileAsync(file, request);

            return Ok(new { filePath, message = "Приватный документ успешно сохранен." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
