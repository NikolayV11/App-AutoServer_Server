using Domain.Models.Users;

namespace Infrastructure.Entities.Profiles;

public class EmloyeeEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public EmployeePosition Position { get; set; }
    public decimal Salary { get; set; }
}
