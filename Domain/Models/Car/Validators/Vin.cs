using System.Text.RegularExpressions;

namespace Domain.Models.Car.Validators;

public class Vin
{
    public  string VIN { get; private set; }
    private static readonly Regex VinStructureRegex = new Regex(@"^[A-HJ-NPR-Z0-9]{17}$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static Result<string> Valid(string vin)
    {
        if (string.IsNullOrWhiteSpace(vin))
            return Result<string>.Failure("Vin не может быть пустым");

        vin = vin.Trim().ToUpper();

        if (!VinStructureRegex.IsMatch(vin))
            return Result<string>.Failure("Не коректный VIN");

        return Result<string>.Success(vin);
    }

    private Vin(string vin)
    {
        VIN = vin;
    }

    public static Result<Vin> Create(string vin)
    {
        Result<string> validVin = Valid(vin);

        if (validVin.IsSuccess)
            return Result<Vin>.Success(new Vin(validVin.Value));

        return Result<Vin>.Failure(validVin.Message);
    }
}
