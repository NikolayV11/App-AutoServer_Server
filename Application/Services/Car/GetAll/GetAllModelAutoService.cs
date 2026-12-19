using Application.DTOs.Car.Response;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Car;

namespace Application.Services.Car.GetAll;

public class GetAllModelAutoService : IGetTypeNoPagetService<List<GetModelAutoResponse>, Guid>
{
    private readonly IGetByListRepository<ModelAuto, Guid> _repository;

    public GetAllModelAutoService(IGetByListRepository<ModelAuto, Guid> repository)
    {
        _repository = repository;
    }

    public async Task<List<GetModelAutoResponse>> GetAsync(Guid value, CancellationToken token)
    {
        var model = await _repository.GetByListAsync(value, token);

        return model.ConvertAll(m => new GetModelAutoResponse(
            m.Id, m.ManufacturerId,
            m.Model));
    }
}
