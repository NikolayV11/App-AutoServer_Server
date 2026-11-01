namespace Domain.Models.Users;

public class EmployeeProfile
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public EmployeePosition Position { get; private set; }
    public decimal Salary { get; private set; }

    private EmployeeProfile(
        Guid id, Guid userId, 
        EmployeePosition position, decimal salary)
    {
        Id = id;
        UserId = userId;
        Position = position;
        Salary = salary;
    }

    public static EmployeeProfile Create(Guid id, Guid userId,  EmployeePosition position, decimal salary)
    {
        return new EmployeeProfile(id, userId, position, salary);
    }
}
