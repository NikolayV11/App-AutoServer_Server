namespace Application.DTOs.Users.Request;

public record CreateUserRequest(
    string FirstName, string LastName, 
    string Email, string Password);
