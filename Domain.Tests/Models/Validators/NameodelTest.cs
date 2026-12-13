using Domain.Models.Car.Validators;

namespace Domain.Tests.Models.Validators;

public class NameodelTest
{
    [Theory]
    [InlineData("nam*e")]
    public void Valide_ProhibitedСharacters(string name)
    {
        Action result = () => NameModel.Create(name);

        Assert.Throws<InvalidOperationException>(result);
    }

    [Theory]
    [InlineData("as -  dd", "as - dd")]
    [InlineData("M- 5", "M-5")]
    public void Test_removing_xtra_spaces(string name, string isValid)
    {
       var result = NameModel.Create(name);

        result.Value.Should().Be(isValid);
    }
}
