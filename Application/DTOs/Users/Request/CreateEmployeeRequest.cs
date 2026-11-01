using Domain.Models.Users;

namespace Application.DTOs.Users.Request;

public record CreateEmployeeRequest(Guid UserId, EmployeePosition EmployeePosition, decimal Salary);
