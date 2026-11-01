using API.Abstractions.Services.Failes;
using Application.DTOs.Failes.Request;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace API.Services.Failes;

public class UploadPublicFaileService : WorkingWithFailesService, IUploadFaileService<UploadPublicFaileRequest>
{
    private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".svg", ".pdf" };
    private readonly IWebHostEnvironment _web;

    public UploadPublicFaileService(IWebHostEnvironment web)
    {
        _web = web;
    }

    // Имя метода исправлено под ваш интерфейс IUploadFaileService
    public async Task<string> UploadFaileAsync(IFormFile faile, UploadPublicFaileRequest data)
    {
        ValidateFile(faile);

        var extension = Path.GetExtension(faile.FileName).ToLower();
        if (!_allowedExtensions.Contains(extension))
            throw new ArgumentException("Недопустимый тип файла.");

        string safeSubFolder = ClaenSubFolder(data.SubFolder);
        string uploadsFolder = Path.Combine(_web.WebRootPath, "uploads", "public", safeSubFolder);
        EnsureDirectoryExists(uploadsFolder);

        string uniqueFileName = $"{data.UserId}_{Guid.NewGuid()}{extension}";
        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        await SaveFaileToDiskAsync(faile, filePath);

        string relativeUrl = string.IsNullOrEmpty(safeSubFolder)
            ? $"/uploads/public/{uniqueFileName}"
            : $"/uploads/public/{safeSubFolder}/{uniqueFileName}";

        return relativeUrl.Replace('\\', '/');
    }
}
