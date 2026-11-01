using API.Abstractions.Services.Failes;
using Application.DTOs.Failes.Request;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace API.Services.Failes;

public class UploadPrivateFaileService : WorkingWithFailesService, IUploadFaileService<UploadPrivateFaileRequest>
{
    private readonly IWebHostEnvironment _web;

    public UploadPrivateFaileService(IWebHostEnvironment web)
    {
        _web = web;
    }

    // Имя метода строго по интерфейсу: UploadFaileAsync
    public async Task<string> UploadFaileAsync(IFormFile faile, UploadPrivateFaileRequest data)
    {
        ValidateFile(faile);

        string safeSubFolder = ClaenSubFolder(data.SubFolder);
        // Используем ContentRootPath для приватного хранилища
        string privateFolder = Path.Combine(_web.ContentRootPath, "PrivateFiles", safeSubFolder);
        EnsureDirectoryExists(privateFolder);

        string uniqueFileName = $"{Guid.NewGuid()}_{faile.FileName}";
        string filePath = Path.Combine(privateFolder, uniqueFileName);

        await SaveFaileToDiskAsync(faile, filePath);

        // Возвращаем путь относительно папки PrivateFiles для записи в PostgreSQL
        return string.IsNullOrEmpty(safeSubFolder)
            ? uniqueFileName
            : Path.Combine(safeSubFolder, uniqueFileName).Replace('\\', '/');
    }
}
