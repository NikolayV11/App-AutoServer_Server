using Application.DTOs.Car.Request;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Exceptions;
using Domain.Models;
using Domain.Models.Car;
using Domain.Models.Car.Validators;

namespace Application.Services.Car.Create
{
    internal class CreateAutoUserService(
        ICreateRepository<AutoUser> createRepository,
        IGetBoolRepository<CreateAutoUserRequest> boolRepository,
        IGetCountRepository<Guid> getCount) : ICreateService<CreateAutoUserRequest>
    {
        private const int MaxCarsLimit = 3;

        public async Task<bool> CreateAsync(CreateAutoUserRequest data)
        {
            try
            {
                var dto = ValidateAndNormalize(data);

                await EnsureAutoDoesNotExistAsync(dto);
                await EnsureClientLimitNotExceededAsync(dto.ClientId);

                var autoUser = AutoUser.Create(
                        Guid.NewGuid(), dto.ClientId, dto.ManufacturerId,
                        dto.VIN, dto.Color, dto.NumberAuto, dto.CarBodyType, dto.Region
                    );

                return await createRepository.CreateAsync(autoUser);
            }
            catch (Exception ex) when (ex is ArgumentException or AlreadyExistsException or LimitExceededException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Ошибка при сохранении автомобиля клиента в базу данных.", ex);
            }
        }

        private static CreateAutoUserRequest ValidateAndNormalize(CreateAutoUserRequest rawData)
        {
            var resultVin = Vin.Create(rawData.VIN);
            if (!resultVin.IsSuccess)
                throw new ArgumentException(resultVin.Message);

            return new CreateAutoUserRequest(
                GuidCheckEmpty.CheckEmpty(rawData.ClientId),
                GuidCheckEmpty.CheckEmpty(rawData.ManufacturerId),
                resultVin.Value.VIN,
                rawData.Color,
                NumberAuto.Validate(rawData.NumberAuto),
                rawData.CarBodyType,
                rawData.Region
            );
        }

        private async Task EnsureAutoDoesNotExistAsync(CreateAutoUserRequest validatedData)
        {
            var isAlreadyExists = await boolRepository.ExistsAsync(validatedData);
            if (isAlreadyExists)
                throw new AlreadyExistsException("Машина с такими данными уже добавлена.");
        }

        private async Task EnsureClientLimitNotExceededAsync(Guid clientId)
        {
            var currentCount = await getCount.GetCountAsync(clientId);
            if (currentCount >= MaxCarsLimit)
                throw new LimitExceededException($"Количество машин в гараже превышает {MaxCarsLimit}.");
        }
    }
}
