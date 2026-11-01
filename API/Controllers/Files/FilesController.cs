using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Files;

[ApiController]
[Route("api/files")]
public class FilesController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public FilesController(IWebHostEnvironment env)
    {
        _env = env;
    }

    /// <summary>
    /// Доступ к файлу по URL. Доступно только авторизованным пользователям с ролью Admin.
    /// URL для вызова: GET /api/files/reports/report_2026.pdf
    /// </summary>
    [HttpGet("{*filePath}")] // Использование * позволяет принимать вложенные пути (например, "reports/1.pdf")
    [Authorize(Roles = "Admin")] // ТРЕБОВАНИЕ: Доступ только для Администраторов
    public IActionResult GetPrivateFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return BadRequest(new { error = "Путь к файлу не указан." });
        }

        // Строим безопасный абсолютный путь к папке PrivateFiles
        string privateFilesRoot = Path.Combine(_env.ContentRootPath, "PrivateFiles");
        string absolutePath = Path.GetFullPath(Path.Combine(privateFilesRoot, filePath));

        // ЗАЩИТА (Path Traversal): Проверяем, что пользователь не пытается выйти из папки с помощью "../../"
        if (!absolutePath.StartsWith(privateFilesRoot, StringComparison.OrdinalIgnoreCase))
        {
            return Forbid(); // Отказываем в доступе
        }

        // Проверяем, существует ли файл физически на диске
        if (!System.IO.File.Exists(absolutePath))
        {
            return NotFound(new { error = "Файл не найден." });
        }

        // Автоматически определяем Content-Type файла (например, application/pdf, image/jpeg)
        var provider = new FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(absolutePath, out var contentType))
        {
            contentType = "application/octet-stream"; // Дефолтный тип для бинарных данных
        }

        // Возвращаем файл. Браузер скачает или отобразит его, используя валидную сессию куки.
        return PhysicalFile(absolutePath, contentType, Path.GetFileName(absolutePath));
    }
}
