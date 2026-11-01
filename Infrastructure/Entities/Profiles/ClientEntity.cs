namespace Infrastructure.Entities.Profiles;

public class ClientEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal Discount { get; set; }
}
