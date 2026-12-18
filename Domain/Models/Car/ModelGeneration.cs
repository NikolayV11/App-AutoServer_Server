using Domain.Models.Car.Validators;
using Domain.Models.Users;

namespace Domain.Models.Car;

public class ModelGeneration
{
    public Guid Id { get; private set; }
    public Guid ModelAutoId { get; private set; }
    public Generation Generation { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }

    private ModelGeneration(
        Guid id, Guid modelAutoId,
        Generation generation,
        DateOnly startDate, DateOnly? endDate)
    {
        var dates = GenerationDate.Create(startDate, endDate);

        Id = GuidCheckEmpty.CheckEmpty(id); 
        ModelAutoId = GuidCheckEmpty.CheckEmpty(modelAutoId);
        Generation = generation;
        StartDate = dates.StartDate;
        EndDate = dates.EndDate;
    }

    public static ModelGeneration Create(
        Guid id, Guid modelAutoId,
        Generation generation, DateOnly startDate, DateOnly? endDate)
    {
        return new ModelGeneration(id, modelAutoId, generation, startDate, endDate);
    }

    public void UpGenerationDate(DateOnly startData, DateOnly? endData)
    {
        var data = GenerationDate.Create(startData, endData);

        StartDate = data.StartDate;
        EndDate = data.EndDate;
    }

    public void UpGeneration(Generation generation)
    {
        Generation = generation;
    }

    public void UpModelAutoId(Guid modelAutoId, UserRole role)
    {
        if (UserRole.Admin != role)
            throw new UnauthorizedAccessException(nameof(role));

        ModelAutoId = GuidCheckEmpty.CheckEmpty(modelAutoId);
    }
}
