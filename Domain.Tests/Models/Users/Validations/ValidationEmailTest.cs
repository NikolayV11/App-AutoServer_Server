using Domain.Models.Users.Validations;

namespace Domain.Tests.Models.Users.Validations;

public class ValidationEmailTest
{
    // 1. Тест для ПРОВЕРКИ ОШИБОК (Негативные сценарии)
    [Theory]
    [InlineData("invalid-email")]     // Нет собаки и точки
    [InlineData("user@")]             // Нет домена
    [InlineData("@mail.ru")]          // Нет имени ящика
    [InlineData("user@mail.")]        // Нет доменной зоны
    [InlineData("user@.ru")]          // Пустой поддомен
    public void ValidateAndFormatEmail_WithInvalidEmail_ShouldThrowArgumentException(string invalidEmail)
    {
        // Arrange & Act
        Action act = () => ValidatorEmail.ValidateAndFormatEmail(invalidEmail);

        // Assert
        // Теперь все тесты станут зелеными, так как валидатор гарантированно содержит слово "Email" в ошибках
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Email*");
    }

    // 2. Тест для УСПЕШНОГО СЦЕНАРИЯ (Позитивный сценарий)
    [Theory]
    [InlineData("  USER@mail.ru ", "user@mail.ru")]              // Проверяем удаление пробелов и нижний регистр
    [InlineData("Director@accounting.chelsu.ru", "director@accounting.chelsu.ru")] // Проверяем сложные поддомены
    public void ValidateAndFormatEmail_WithValidEmail_ShouldReturnTrimmedAndLowercaseEmail(string validEmail, string expectedEmail)
    {
        // Act
        var result = ValidatorEmail.ValidateAndFormatEmail(validEmail);

        // Assert
        result.Should().Be(expectedEmail);
    }
}
