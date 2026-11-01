using Microsoft.AspNetCore.Http;
namespace API.Services.Failes;

public abstract class WorkingWithFailesService
{
    protected void ValidateFile(IFormFile file)
    {
        if(file is null || file.Length == 0)
            throw new ArgumentException("Файл не выбран или пуст.");
    }
    protected void EnsureDirectoryExists(string path)
    {
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
    }
    protected async Task SaveFaileToDiskAsync(IFormFile file, string filePath)
    {
        using var fileStream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(fileStream);
    }

    protected string ClaenSubFolder(string? subFlolder)
    {
        if(string.IsNullOrWhiteSpace(subFlolder))
            return string.Empty;

        // Убираем точки и слеши, оставляя только чистые имена папок
        return subFlolder
            .Replace("..", "")
            .Trim('/', '\\');
    }
}
