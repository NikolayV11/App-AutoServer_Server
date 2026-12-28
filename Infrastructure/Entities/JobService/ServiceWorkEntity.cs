namespace Infrastructure.Entities.JobService;

public class ServiceWorkEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateOnly UpDate { get; set; }
}
