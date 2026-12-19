using Application.DTOs.Car.Request;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Exceptions;
using Domain.Models.Car;
using Domain.Models.Car.Validators;

namespace Application.Services.Car.Create;

public class CreateModelAutoService : ICreateService<CreateModelAutoRequest>
{
    private readonly ICreateRepository<ModelAuto> _repository;
    private readonly IGetSingleByRepository<ModelAuto, string> _getRepository;

    public CreateModelAutoService(
        ICreateRepository<ModelAuto> repository,
        IGetSingleByRepository<ModelAuto, string> getModelAuto)
    {
        _repository = repository;
        _getRepository = getModelAuto;
    }

    public async Task<bool> CreateAsync(CreateModelAutoRequest data)
    {
        var nameModel = VehicleTitle.Create(data.Model);

        var entity = await _getRepository.GetSingleByAsync(nameModel);

        if (entity?.ManufacturerId == data.ManufacturerId && entity?.Model == data.Model)
            throw new DuplicateNameException(nameModel);

        var modelAuto = ModelAuto.Create(
            Guid.NewGuid(), data.ManufacturerId,
            data.Model);
            
        var isCreate = await _repository.CreateAsync(modelAuto);

        if (!isCreate)
            throw new Exception("Модел автомобиля не создана.");

        return isCreate;
    }
}
