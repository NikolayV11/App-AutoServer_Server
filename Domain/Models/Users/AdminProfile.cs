namespace Domain.Models.Users;

public class AdminProfile
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Department { get; private set; }
    public decimal Salary { get; private set; }
    private AdminProfile(Guid id, Guid userId, string department, decimal salary) {
        Id = id;
        UserId = userId;
        Department = department;
        Salary = salary;
    }

    public static AdminProfile Create(
        Guid id, Guid userId, string department, decimal salary)
    {
        return new AdminProfile(id, userId, department, salary);
    }
}
