namespace Infrastructure.Entities.Profiles;

public class AdminEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Department {  get; set; } = string.Empty;
    public decimal Salary { get; set; }
}
