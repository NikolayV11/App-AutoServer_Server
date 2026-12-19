using Application.DTOs.Car.Request;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Car;

namespace Application.Services.Car.Create;

public class CreateModelGenerationService : ICreateService<CreateModelGenerationRequest>
{
    private readonly ICreateRepository<ModelGeneration> _repository;

    public CreateModelGenerationService(ICreateRepository<ModelGeneration> repository)
    {
        _repository = repository;
    }

    public async Task<bool> CreateAsync(CreateModelGenerationRequest data)
    {
        var model = ModelGeneration.Create(
            Guid.NewGuid(), data.ModelAutoId, data.Generation, data.StartDate, data.EndDate
            );

        var isCreate = await _repository.CreateAsync( model );

        return isCreate ? true : throw new Exception("Поколение модели не создано");
    }
}
