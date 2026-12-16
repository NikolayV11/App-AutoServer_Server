using Domain.Models.Car.Validators;

namespace Domain.Models.Car;

public class Manufacturer
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }

    private Manufacturer(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public static Manufacturer Create(Guid id,string name)
    {
        return new Manufacturer(id, VehicleTitle.Create(name));
    }

    public void UpName(string name)
    {
        Name = VehicleTitle.Create(name);
    }
}
