using Application.DTOs.Car.Request;
using Application.DTOs.Car.Response;
using Domain.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Cars;

[Route("api/[controller]")]
[ApiController]
public class GenerationController : ControllerBase
{
    private readonly ICreateService<CreateModelGenerationRequest> _createService;
    private readonly IGetTypeNoPagetService<List<GetModelGenerationResponce>, Guid> _getAllService;
    
    public GenerationController(ICreateService<CreateModelGenerationRequest> createService,
        IGetTypeNoPagetService<List<GetModelGenerationResponce>, Guid> getAllService)
    {
        _createService = createService;
        _getAllService = getAllService;
    }

    [HttpPost("create")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateAsync([FromBody] CreateModelGenerationRequest model)
    {
        await _createService.CreateAsync(model);

        return Ok(new { message = "Успешно создано.", name = model.Generation });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Guid id, CancellationToken token)
    {
        return Ok(await _getAllService.GetAsync(id, token));
    }
}
