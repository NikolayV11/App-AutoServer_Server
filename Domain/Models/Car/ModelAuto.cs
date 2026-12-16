using Domain.Models.Car.Validators;
using Domain.Models.Users;

namespace Domain.Models.Car;

public class ModelAuto
{
    public Guid Id { get; private set; }
    public Guid ManufacturerId { get; private set; }
    public string Model {  get; private set; } = string.Empty;
    public Generation Generation { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }

    private ModelAuto(
        Guid id, Guid manufacturerId,
        string model, Generation generation,
        DateOnly startDate, DateOnly? endDate)
    {
        Id = id;
        ManufacturerId = manufacturerId;
        Model = model;
        Generation = generation;
        StartDate = startDate;
        EndDate = endDate;
    }

    public void UpGenerationDate(DateOnly startData, DateOnly? endData)
    {
        var data = GenerationDate.Create(startData, endData);

        StartDate = data.StartDate;
        EndDate= data.EndDate;
    }

    public void UpGeneration(Generation generation)
    {
        Generation = generation;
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

        ManufacturerId = manufacturerId;
    }

    public static ModelAuto Create(
        Guid id, Guid manufacturerId,
        string model, Generation generation,
        DateOnly startDate, DateOnly? endDate)
    {
        var nameModel = VehicleTitle.Create(model);
        var dates = GenerationDate.Create(startDate, endDate);

        return new ModelAuto(
            id, manufacturerId, nameModel, generation,
            dates.StartDate, dates.EndDate);
    }
}