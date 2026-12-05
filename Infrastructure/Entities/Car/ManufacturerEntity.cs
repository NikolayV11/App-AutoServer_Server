namespace Infrastructure.Entities.Car;

public class ManufacturerEntity
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }

    private ManufacturerEntity(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public static ManufacturerEntity Create(Guid id, string name)
    {
        return new ManufacturerEntity(id, name);
    }

    public void UpName(string name)
    {
        Name = name;
    }
}
