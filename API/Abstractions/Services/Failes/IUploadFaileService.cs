using Microsoft.AspNetCore.Http;

namespace API.Abstractions.Services.Failes;

public interface IUploadFaileService<TType>
{
    Task<string> UploadFaileAsync(IFormFile faile, TType data);
}
