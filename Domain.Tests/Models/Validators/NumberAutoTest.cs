using System;
using System.Collections.Generic;
using System.Text;
using Domain.Models.Car.Validators;

namespace Domain.Tests.Models.Validators;

public class NumberAutoTest
{
    [Fact]
    public void Validet_numer()
    {
        var number = NumberAuto.Validate("р435ук74");
        Assert.Equal(number, "Р435УК74");
    }

    [Theory]
    [InlineData("Р 534 ВС 174", "Р534ВС174")]
    [InlineData("В 999 ВВ 777", "В999ВВ777")]
    public void RemovingSpaces(string number, string expected)
    {
        var result = NumberAuto.Validate(number);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Test_ArgumentNullException()
    {
        Action ex = () => NumberAuto.Validate("");

        Assert.Throws<ArgumentNullException>(ex);
    }

    [Theory]
    [InlineData("я424пр74")]
    [InlineData("Ы5678кр74")]
    public void Test_ArgumentException_InvalidCharacters(string number)
    {
        Action ex = () => NumberAuto.Validate(number);

        Assert.Throws<ArgumentException>(ex);
    }

    [Theory]
    [InlineData("В000НУ74")]
    [InlineData("В001НУ00")]
    [InlineData("В000НУ00")]
    public void Test_ArgumentException_IsZero(string number)
    {
        Action result = () => NumberAuto.Validate(number);

        Assert.Throws<ArgumentException>(result);
    }
}
