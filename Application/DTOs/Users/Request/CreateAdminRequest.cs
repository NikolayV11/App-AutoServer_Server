namespace Application.DTOs.Users.Request;

public record CreateAdminRequest(Guid UserId, string Department, decimal Salary);
