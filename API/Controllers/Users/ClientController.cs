using Application.DTOs.Users.Response;
using Domain.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Users;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ClientController : ControllerBase
{
    private readonly IGetByTypeService<GetClientProfileResponse, Guid> _client;

    public ClientController(IGetByTypeService<GetClientProfileResponse, Guid> client)
    {
        _client = client;
    }

    [HttpGet]
    public async Task<IActionResult> GetClient([FromQuery] Guid id)
    {
        Console.WriteLine(id);
        var client = await _client.GetByAsync(id);
        return Ok(client);
    }
}
