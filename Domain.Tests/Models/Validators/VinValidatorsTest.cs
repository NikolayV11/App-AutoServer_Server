using Domain.Models.Car.Validators;

namespace Domain.Tests.Models.Validators;

public class VinValidatorsTest
{
    // 1. ПОЗИТИВНЫЕ ТЕСТЫ (Эти VIN-коды правильные, метод ДОЛЖЕН вернуть true)
    [Theory]
    [InlineData("wta21073x00000000")]
    [InlineData("XTAGFL110H0012345")]
    [InlineData("WBA0A000000000000")]
    public void IsValid_ShouldReturnTrue_ForValidInternationalVins(string vin)
    {
        var result = Vin.Create(vin);
        Assert.True(result.IsSuccess);
    }

    // 2. НЕГАТИВНЫЕ ТЕСТЫ (Эти VIN-коды с ошибками, метод ДОЛЖЕН вернуть false)
    [Theory]
    [InlineData("1HGCR2F8IEA000000")] // Ошибка: содержит запрещенную букву 'I'
    [InlineData("XTAGFqL110H00123")]   // Ошибка: слишком короткий (15 символов вместо 17)
    public void IsValid_ShouldReturnFalse_ForInvalidVins(string vin)
    {
        var result = Vin.Create(vin);
        //Assert.False(result);
        result.IsSuccess.Should().BeFalse();
    }

    [Theory]
    [InlineData("  xta210990y1234567  ")] // Пробелы и нижний регистр
    [InlineData("\tJHMGD18508S123456\n")] // Табуляция и перенос строки
    [InlineData("wvwzzz1kzaw123456")]     // Только нижний регистр
    public void IsValid_ValidVinWithSpacesAndLowerCase_ReturnsTrue(string vin)
    {
        // Act
        var result = Vin.Create(vin);

        // Assert
        Assert.True(result.IsSuccess);
    }

}
