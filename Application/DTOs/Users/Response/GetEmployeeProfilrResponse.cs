using Domain.Models.Users;

namespace Application.DTOs.Users.Response;

public record GetEmployeeProfilrResponse(Guid Id, Guid UserId, EmployeePosition Position, decimal Salary);