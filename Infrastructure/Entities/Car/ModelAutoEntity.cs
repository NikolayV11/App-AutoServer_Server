using Domain.Models.Car;

namespace Infrastructure.Entities.Car;

public class ModelAutoEntity
{
    public Guid Id { get; set; }
    public Guid ManufacturerId { get; set; }
    public string Model { get; set; } = string.Empty;
    public Generation Generation { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}
