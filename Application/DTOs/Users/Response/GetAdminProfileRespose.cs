namespace Application.DTOs.Users.Response;

public record GetAdminProfileRespose(Guid Id, Guid UserId, string Department, decimal Salary);
