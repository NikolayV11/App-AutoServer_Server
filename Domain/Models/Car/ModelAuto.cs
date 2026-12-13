namespace Domain.Models.Car;

public class ModelAuto
{
    public Guid Id { get; private set; }
    public Guid ManufacturerId { get; private set; }
    public string Model {  get; private set; } = string.Empty;
    public Generation Generation { get; private set; }
    public CarBodyType CarBodyType { get; private set; }
    public DateTime CreateAt { get; private set; }
    public DateTime? EndDate { get; private set; }
}