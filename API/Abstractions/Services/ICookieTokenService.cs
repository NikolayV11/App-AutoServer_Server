using Application.DTOs.Users.Response;

namespace API.Abstractions.Services;

public interface ICookieTokenService
{
    void SetTokenCookie(GetUserResponse user);
    void RemoveTokenCookie();
}
