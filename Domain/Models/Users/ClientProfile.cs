namespace Domain.Models.Users;

public class ClientProfile
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Discount {  get; private set; }

    private ClientProfile(Guid id, Guid userId, decimal discount)
    {
        Id = id;
        UserId = userId;
        Discount = discount;
    }

    public static ClientProfile Create(Guid id, Guid userId, decimal discount)
    {
        return new ClientProfile(id, userId, discount);
    }
}
