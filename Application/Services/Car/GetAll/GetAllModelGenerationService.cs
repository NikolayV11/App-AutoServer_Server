using Application.DTOs.Car.Response;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Car;

namespace Application.Services.Car.GetAll;

public class GetAllModelGenerationService : IGetTypeNoPagetService<List<GetModelGenerationResponce>, Guid>
{
    private readonly IGetByListRepository<ModelGeneration, Guid> _repository;

    public GetAllModelGenerationService(IGetByListRepository<ModelGeneration, Guid> repository)
    {
        _repository = repository;
    }

    public async Task<List<GetModelGenerationResponce>> GetAsync(Guid value, CancellationToken token)
    {
        var modelGeneration = await _repository.GetByListAsync(value, token);

        return modelGeneration.ConvertAll(
            m => new GetModelGenerationResponce(
                m.Id, m.ModelAutoId, m.Generation, m.StartDate, m.EndDate
                ));
    }
}
