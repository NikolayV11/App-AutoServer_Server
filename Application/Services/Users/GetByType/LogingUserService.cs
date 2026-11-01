using Application.DTOs.Users.Request;
using Application.DTOs.Users.Response;
using Domain.Abstractions.Repositories;
using Domain.Abstractions.Services;
using Domain.Models.Users;

namespace Application.Services.Users.GetByType;

public class LogingUserService : IGetByTypeService<GetUserResponse, LoginUserRequest>
{
    private readonly IPasswordHasher _passwordHasher;
    private readonly IGetSingleByRepository<User, string> _userRepository;
    public LogingUserService(IPasswordHasher passwordHasher, IGetSingleByRepository<User, string> userRepository)
    {
        _passwordHasher = passwordHasher;
        _userRepository = userRepository;
    }

    public async Task<GetUserResponse?> GetByAsync(LoginUserRequest value)
    {
        var user = await _userRepository.GetSingleByAsync(value.Email);
        if (user is null)
            throw new ArgumentException("Пользовотель не найден");

        var isPassword = _passwordHasher.VerifyPassword(value.Password, user.PasswordHash);
        if (!isPassword)
            throw new ArgumentException("Пароль не верный");

        return new GetUserResponse(user.Id, user.FirstName, user.LastName, user.Email, user.Role);
    }
}
