namespace Application.DTOs.Car.Response;

public record GetModelAutoResponse(Guid Id, Guid ManufacturerId, string Model);
