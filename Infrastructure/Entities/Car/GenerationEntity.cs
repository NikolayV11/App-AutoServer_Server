using Domain.Models.Car;

namespace Infrastructure.Entities.Car;

public class GenerationEntity
{
    public Generation Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
