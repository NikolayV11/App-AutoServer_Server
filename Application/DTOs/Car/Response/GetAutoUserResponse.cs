using Domain.Models.Car;

namespace Application.DTOs.Car.Response;

public record GetAutoUserResponse
{
    public required Guid Id { get; init; }
    public required string Manufacturer { get; init; }
    public required string Model { get; init; }
    public required Generation Generation { get; init; }
    public required string VIN { get; init; }
    public required string NumberAuto { get; init; }
    public required string Color { get; init; }
    public required DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public CarBodyType? CarBodyType { get; init; }
    public Region? Region { get; init; }
}