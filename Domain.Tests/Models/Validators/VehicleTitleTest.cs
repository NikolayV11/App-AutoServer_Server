using Domain.Models.Car.Validators;

namespace Domain.Tests.Models.Validators;

public class VehicleTitleTest
{
    [Theory]
    [InlineData("nam*e")]
    public void Valide_ProhibitedСharacters(string name)
    {
        Action result = () => VehicleTitle.Create(name);

        Assert.Throws<InvalidOperationException>(result);
    }

    [Theory]
    [InlineData("---")]
    public void Valide_Hyphen_Exception(string name)
    {
        Action res = () => VehicleTitle.Create(name);

        Assert.Throws<ArgumentException>(res);
    }

    [Theory]
    [InlineData("as -  dd", "as - dd")]
    [InlineData("M- 5", "M - 5")]
    [InlineData("M -5", "M-5")]
    [InlineData("-M-", "M")]
    public void Test_removing_xtra_spaces(string name, string isValid)
    {
       var result = VehicleTitle.Create(name);

        result.Value.Should().Be(isValid);
    }
}
