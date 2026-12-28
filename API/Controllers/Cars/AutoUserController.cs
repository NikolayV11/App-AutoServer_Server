using Application.DTOs.Car.Request;
using Application.DTOs.Car.Response;
using Domain.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Cars;

[Route("api/[controller]")]
[Authorize]
public class AutoUserController(
    ICreateService<CreateAutoUserRequest> _createService,
    IGetTypeNoPagetService<List<GetAutoUserResponse>, Guid> getList
    ) 
    : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateAutoUserRequest auto)
    {
        await _createService.CreateAsync(auto);

        return Ok(new { message = "Машина добавлена." });
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllAuto([FromQuery] Guid clientId, CancellationToken token)
    {
        return Ok(await getList.GetAsync(clientId, token));
    }
}
