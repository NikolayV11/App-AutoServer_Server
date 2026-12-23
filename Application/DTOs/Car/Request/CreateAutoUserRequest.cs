using Domain.Models.Car;

namespace Application.DTOs.Car.Request;

public record CreateAutoUserRequest(
    Guid ClientId, Guid ManufacturerId,
    string VIN, string Color, string NumberAuto,
    CarBodyType? CarBodyType, Region? Region);
