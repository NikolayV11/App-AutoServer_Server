using Domain.Models.Car.Validators;

namespace Domain.Models.Car;

public class AutoUser
{
    public Guid Id { get; private set; }
    public Guid ClientId { get; private set; }
    public Guid ModelGenerationId { get; private set; }
    public string VIN { get; private set; } = string.Empty;
    public string Color { get; private set; } = string.Empty;
    public string NumberAuto { get; private set; } = string.Empty;
    public CarBodyType? CarBodyType { get; private set; }
    public Region? Region { get; private set; }

    private AutoUser(
        Guid id, Guid clientId, Guid modelGenerationId,
        string vin, string color, string numberAuto, CarBodyType? carBodyType, Region? region
        )
    {
        Id = GuidCheckEmpty.CheckEmpty(id);
        ClientId = GuidCheckEmpty.CheckEmpty(clientId);
        ModelGenerationId = GuidCheckEmpty.CheckEmpty(modelGenerationId);
        VIN = ValideVin(vin);
        Color = color;
        NumberAuto = Validators.NumberAuto.Validate(numberAuto);
        CarBodyType = carBodyType;
        Region = region;
    }

    public static AutoUser Create(
        Guid id, Guid clientId, Guid modelGenerationId,
        string vin, string color, string numberAuto, CarBodyType? carBodyType = null, Region? region= null
        )
    {
        return new AutoUser(id, clientId, modelGenerationId, vin, color, numberAuto, carBodyType, region);
    }

    private static string ValideVin(string vin)
    {
        var vinResult = Vin.Create(vin);

        if (!vinResult.IsSuccess) 
            throw new ArgumentException(vinResult.Message);

        return vinResult.Value.VIN;
    }
}
