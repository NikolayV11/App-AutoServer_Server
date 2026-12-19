using Domain.Models.Car;

namespace Application.DTOs.Car.Request;

public record CreateModelGenerationRequest(
    Guid ModelAutoId, Generation Generation, 
    DateOnly StartDate, DateOnly? EndDate);