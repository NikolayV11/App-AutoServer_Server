using Application.DTOs.Car.Request;
using Application.DTOs.Car.Response;
using Domain.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Cars
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        private readonly IGetByTypeService<GetManufacturerRespose, string> _getName;
        private readonly ICreateService<CreateManufacturerRequest> _createManuf;

        public CarsController(IGetByTypeService<GetManufacturerRespose, string> getName, ICreateService<CreateManufacturerRequest> createManuf)
        {
            _getName = getName;
            _createManuf = createManuf;
        }

        [HttpGet]
        public async Task<IActionResult> GetByName([FromQuery] string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new { message = "Название не должно быть пустым." });
            name = name.Trim();
            var car = await _getName.GetByAsync(name);

            return Ok(car);
        }

        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCar([FromBody] CreateManufacturerRequest car)
        {
            var result = await _createManuf.CreateAsync(car);
            if (result)
            {
                return Ok(new {message = "Успешно создана.", name =  car.Name});
            }
            return BadRequest(new {message = "Что-то пошло не так"});
        }
    }
}
