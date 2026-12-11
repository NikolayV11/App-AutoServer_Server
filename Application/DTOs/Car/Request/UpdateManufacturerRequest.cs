namespace Application.DTOs.Car.Request;

public record UpdateManufacturerRequest(Guid Id, string Name, string NewName);
