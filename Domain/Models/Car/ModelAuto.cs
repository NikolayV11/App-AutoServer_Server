using Domain.Models.Car.Validators;
using Domain.Models.Users;

namespace Domain.Models.Car;

public class ModelAuto
{
    public Guid Id { get; private set; }
    public Guid ManufacturerId { get; private set; }
    public string Model {  get; private set; } = string.Empty;

    private ModelAuto(
        Guid id, Guid manufacturerId,
        string model)
    {
        Id = GuidCheckEmpty.CheckEmpty(id);
        ManufacturerId = GuidCheckEmpty.CheckEmpty(manufacturerId);
        Model = VehicleTitle.Create(model);
    }

    public void UpModel(string model)
    {
        Model = VehicleTitle.Create(model);
    }

    public void UpManufactureId(Guid manufacturerId, UserRole role)
    {
        if(role != UserRole.Admin)
        {
            throw new UnauthorizedAccessException(nameof(role));
        }
        
        ManufacturerId = GuidCheckEmpty.CheckEmpty(manufacturerId);
    }

    public static ModelAuto Create(
        Guid id, Guid manufacturerId,
        string model)
    {

        return new ModelAuto(
            id, manufacturerId, model);
    }
}