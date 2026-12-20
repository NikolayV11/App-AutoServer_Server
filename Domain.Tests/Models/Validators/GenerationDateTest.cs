using Domain.Models.Car.Validators;

namespace Domain.Tests.Models.Validators;

public class GenerationDateTest
{
    [Fact]
    public void DateOnly_validStartAndAnd()
    {
        var startDate = new DateOnly(2004, 11, 12);
        var endDate = new DateOnly(2007, 1, 1);
        var dates = GenerationDate.Create(startDate,endDate);

        Assert.NotNull(dates);
        Assert.Equal(startDate, dates.StartDate);
        Assert.Equal(endDate, dates.EndDate);
    }

    [Fact]
    public void DateOnly_InvalidOperationException()
    {
        var startDate = new DateOnly(2001, 11, 29);
        var endDate = new DateOnly(1996, 11, 29);

        Action dates = () => GenerationDate.Create(startDate, endDate);

        Assert.Throws<InvalidOperationException>(dates);
    }

    
}
