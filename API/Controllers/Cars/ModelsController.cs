using Application.DTOs.Car.Request;
using Application.DTOs.Car.Response;
using Domain.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Cars;

[Route("api/[controller]")]
[ApiController]
public class ModelsController : ControllerBase
{
    private readonly ICreateService<CreateModelAutoRequest> _createService;
    private readonly IGetTypeNoPagetService<List<GetModelAutoResponse>, Guid> _getMogel;

    public ModelsController(
        ICreateService<CreateModelAutoRequest> createService,
        IGetTypeNoPagetService<List<GetModelAutoResponse>, Guid> getModel)
    {
        _createService = createService;
        _getMogel = getModel;
    }

    [HttpPost("create")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateModel([FromBody] CreateModelAutoRequest model)
    {
        await _createService.CreateAsync(model);

        return Ok(new {message = "Успешно создана.", name = model.Model});
    }

    [HttpGet]
    public async Task<IActionResult> GetAllModel([FromQuery] Guid modelId, CancellationToken token)
    {
        return Ok(await _getMogel.GetAsync(modelId, token));
    }
}
