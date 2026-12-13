namespace Domain.Models.Car.Validators;

public class GenerationDate
{
    public DateOnly StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }

    private GenerationDate(DateOnly startDate, DateOnly? endDate)
    {
        StartDate = startDate;
        EndDate = endDate;
    }

    public static GenerationDate Create(DateOnly startDate, DateOnly? endDate)
    {
        if (endDate.HasValue && endDate.Value < startDate)
            throw new InvalidOperationException("Дата конца производства не может быть меньше даты начала.");

        return new GenerationDate(startDate, endDate);
    }
}