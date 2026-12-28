using Domain.Models.JobService.Validations;

namespace Domain.Models.JobService;

public class ServiceWork
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public DateOnly UpDate { get; private set; }

    private ServiceWork(Guid id, string name, decimal price, DateOnly upDate)
    {
        Id = id;
        Name = name;
        Price = price;
        UpDate = upDate;
    }

    public static Result<ServiceWork> Create(
        Guid id, string name, decimal price, DateOnly? upDate = null
        )
    {
        try
        {
            GuidCheckEmpty.CheckEmpty(id);
        }
        catch (ArgumentNullException ex)
        {
            return Result<ServiceWork>.Failure(ex.Message);
        }

        var nameResult = ServiceNameValidation.Create(name);
        if (!nameResult.IsSuccess)
            return Result<ServiceWork>.Failure(nameResult.Message);

        var priceResult = PriceJob.CalculateFinalPrice(price);
        if (!priceResult.IsSuccess)
            return Result<ServiceWork>.Failure(priceResult.Message);

        var actualDate = upDate ?? DateOnly.FromDateTime(DateTime.UtcNow);

        return Result<ServiceWork>.Success(
            new ServiceWork(id, nameResult.Value, priceResult.Value, actualDate));
    }
}
