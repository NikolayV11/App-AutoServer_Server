using Domain.Models.Car;

namespace Application.DTOs.Car.Response;

public record GetModelGenerationResponce(
    Guid Id, Guid ModelAutoId,
    Generation Generation,
    DateOnly StartDate, DateOnly? EndDate);