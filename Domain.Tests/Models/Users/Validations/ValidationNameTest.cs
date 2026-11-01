using Domain.Models.Users.Validations;

namespace Domain.Tests.Models.Users.Validations;

public class ValidationNameTest
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void name_validation_for_an_empty_string(string name)
    {
        Action act = () => ValidatorName.ValidateAndFormatFirstName(name);

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*Имя не должно быть пустым*")
            .WithParameterName("name");
    }

}
