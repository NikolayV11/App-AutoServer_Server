using Domain.Models.Users.Validations;

namespace Domain.Models.Users;

public class User
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public Status Status { get; private set; } = Status.Active;
    private User(
        Guid id, string firstName, string lastName, 
        string email, string passwordHash, 
        UserRole userRole, DateTime createdAt, DateTime? deletedAt, Status status)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        Role = userRole;
        CreatedAt = createdAt;
        DeletedAt = deletedAt;
        Status = status;
    }

    public static User Create(
        Guid id, string firstName, string lastName,
        string email, string passwordHash, UserRole userRole, 
        DateTime createdAt, DateTime? deletedAt, Status status)
    {
        return new User(id, ValidatorName.ValidateAndFormatFirstName(firstName), 
            ValidatorName.ValidateAndFormatLastName(lastName), ValidatorEmail.ValidateAndFormatEmail(email), 
            passwordHash, userRole, createdAt, deletedAt, status);
    }
}
