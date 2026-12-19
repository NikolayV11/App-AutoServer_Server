namespace Application.DTOs.Car.Request;

public record CreateModelAutoRequest(Guid ManufacturerId, string Model);