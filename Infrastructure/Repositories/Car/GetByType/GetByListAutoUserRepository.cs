using Application.DTOs.Car.Response;
using Domain.Abstractions.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Car.GetByType;

internal class GetByListAutoUserRepository(AppDbContext context) : IGetByListRepository<GetAutoUserResponse, Guid>
{
    public async Task<List<GetAutoUserResponse>> GetByListAsync(Guid value, CancellationToken token)
    {
        var e = await context.AutoUsers.FirstOrDefaultAsync(e=>e.ClientId==value);
        if(e != null)
            Console.WriteLine(e.VIN);

                                    var result = await (
                                        from auto in context.AutoUsers.AsNoTracking()
                                        where auto.ClientId == value
                            
                                        // Поиск по связям по ключу
                                        // Связь с таблицей Модель поколений
                                        join modelGeneration in context.ModelGeneration on auto.ModelGenerationId equals modelGeneration.Id
                            
                                        // Связь таблицы модели поколения с моделью автомобиля
                                        join model in context.Models on modelGeneration.ModelAutoId equals model.Id
                            
                                        // Связь модели автомобиля с производителем
                                        join manufacturer in context.Manufacturers on model.ManufacturerId equals manufacturer.Id
                            
                                        // Склеиваем полученные данные
                                        select new GetAutoUserResponse
                                            {
                                                Id = auto.Id,
                                                Manufacturer = manufacturer.Name,
                                                Model = model.Model,
                                                Generation = modelGeneration.Generation,
                                                VIN = auto.VIN,
                                                NumberAuto = auto.NumberAuto,
                                                Color = auto.Color,
                                                StartDate = modelGeneration.StartDate,
                                                EndDate = modelGeneration.EndDate,
                                                CarBodyType = auto.CarBodyType,
                                                Region = auto.Region
                                            }
                                        ).ToListAsync(token);
                            
        return result;
    }
}
