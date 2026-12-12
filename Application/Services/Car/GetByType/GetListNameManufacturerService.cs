using Application.DTOs.Car.Response;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;

namespace Application.Services.Car.GetByType;

public class GetListNameManufacturerService : IGetListNameService<List<GetManufacturerRespose>>
{
    private readonly IGetByListRepository<GetManufacturerRespose, string> _getList;

    public GetListNameManufacturerService(IGetByListRepository<GetManufacturerRespose, string> getList)
    {
        _getList = getList;
    }

    public async Task<List<GetManufacturerRespose>> GetListName(string name, CancellationToken token)
    {
        var cleanName = name?.Trim(' ', '"', '\'');
        if (string.IsNullOrWhiteSpace(cleanName))
            throw new InvalidOperationException("Строка производителя не может быть пустой.");

        return await _getList.GetByListAsync(name, token);
    }
}
