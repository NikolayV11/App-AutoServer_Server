using Application.DTOs.Car.Request;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Car;

namespace Application.Services.Car.Create;

public class CreateModelGenerationService : ICreateService<CreateModelGenerationRequest>
{
    private readonly ICreateRepository<ModelGeneration> _repository;
    private readonly IGetSingleByRepository<ModelGeneration, CreateModelGenerationRequest> _getRepository;
    public CreateModelGenerationService(ICreateRepository<ModelGeneration> repository,
        IGetSingleByRepository<ModelGeneration, CreateModelGenerationRequest> getRepository)
    {
        _repository = repository;
        _getRepository = getRepository;
    }

    public async Task<bool> CreateAsync(CreateModelGenerationRequest data)
    {
        var e = await _getRepository.GetSingleByAsync(data);

        if(e is not null)
        {
            if (string.Equals(e.ModelAutoId, data.ModelAutoId) && e.Generation == data.Generation)
                throw new Exception("Уже поколение существует.");
        }

        var model = ModelGeneration.Create(
            Guid.NewGuid(), data.ModelAutoId, data.Generation, data.StartDate, data.EndDate
            );

        var isCreate = await _repository.CreateAsync( model );

        return isCreate ? true : throw new Exception("Поколение модели не создано");
    }
}
