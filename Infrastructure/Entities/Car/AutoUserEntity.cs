using Domain.Models.Car;

namespace Infrastructure.Entities.Car;

public class AutoUserEntity
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid ModelGenerationId { get; set; }
    public string VIN { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string NumberAuto { get; set; } = string.Empty;
    public CarBodyType? CarBodyType { get; set; }
    public Region? Region { get; set; }
}
