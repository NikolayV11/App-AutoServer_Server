using Domain.Models.Car.Validators;

namespace Domain.Tests.Models.Validators;

public class VehicleTitleTest
{
    [Theory]
    [InlineData("nam*e")]
    [InlineData("nam@e")]
    [InlineData("name!")]
    [InlineData("name#1")]
    public void Valide_ProhibitedСharacters(string name)
    {
        Action result = () => VehicleTitle.Create(name);

        // Перехватываем исключение в переменную
        var exception = Assert.Throws<InvalidOperationException>(result);

        // 1. Проверяем точное совпадение текста ошибки
        Assert.Equal("Содержит запрещенные символы.", exception.Message);

        // 2. Или проверяем, что сообщение содержит нужную фразу
        //Assert.Contains("символы", exception.Message);

    }

    [Theory]
    [InlineData("---")]
    public void Valide_Hyphen_Exception(string name)
    {
        Action res = () => VehicleTitle.Create(name);

        Assert.Throws<ArgumentException>(res);
    }

    [Theory]
    [InlineData("as -  dd", "as-dd")]
    [InlineData("M- 5", "M-5")]
    [InlineData("M -5", "M-5")]
    public void Test_removing_xtra_spaces(string name, string isValid)
    {
       var result = VehicleTitle.Create(name);

        result.Should().Be(isValid);
    }

    [Theory]
    [InlineData("m")]
    [InlineData("mg")]
    public void Test_LingthTitle_ArgumentException(string name)
    {
        Action r = () => VehicleTitle.Create(name);

        var exception = Assert.Throws<ArgumentException>(r);

        Assert.StartsWith("Имя не может быть меньше 3 симвалов.", exception.Message);

        Assert.Equal("name", exception.ParamName);
    }
}
