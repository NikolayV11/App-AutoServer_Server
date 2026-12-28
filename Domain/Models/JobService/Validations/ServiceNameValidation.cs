using Domain.Models.Car.Validators;

namespace Domain.Models.JobService.Validations;

public static class ServiceNameValidation
{
    public static Result<string> Create(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result<string>.Failure("Название услуги не может быть пустым.");

        try
        {
            return Result<string>.Success(VehicleTitle.Create(name));
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            // Убираем технический суффикс "(Parameter 'name')"
            var cleanMessage = ex.Message.Split(" (Parameter")[0];
            return Result<string>.Failure(cleanMessage);
        }
    }
}
