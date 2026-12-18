using Domain.Models.Car;

namespace Infrastructure.Entities.Car;

public class ModelGenerationEntity
{
    public Guid Id { get; set; }
    public Guid ModelAutoId { get; set; }
    public Generation Generation { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}
