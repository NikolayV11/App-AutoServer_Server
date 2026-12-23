using Domain.Models.Car;

namespace Infrastructure.Entities.Car;

public class CarBodyTypeEntity
{
    public CarBodyType Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
