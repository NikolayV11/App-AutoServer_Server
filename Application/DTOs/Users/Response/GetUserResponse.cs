using Domain.Models;
using Domain.Models.Users;

namespace Application.DTOs.Users.Response;

public record GetUserResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    UserRole Role
    );
