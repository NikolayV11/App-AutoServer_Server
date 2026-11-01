using Domain.Models;
using Domain.Models.Users;

namespace Domain.Tests.Models.Users;

public class UserTest
{
    // Вспомогательный метод для генерации базовых валидных данных
    private (Guid Id, string FName, string LName, string Email, string Pass, UserRole Role, Status Stat) GetValidUserData() =>
        (Guid.NewGuid(), "Иван", "Иванов", "user@mail.ru", "hash123", UserRole.Client, Status.Active);

    // 1. Позитивный тест (ваш вариант)
    [Fact]
    public void Create_WithValidData_ShouldReturnSuccessfullyFormattedUser()
    {
        // Arrange
        var (id, fName, lName, email, pass, role, status) = GetValidUserData();
        string inputFirstName = "иВаН ";
        string inputLastName = " иВаНоВ-сибиряк";

        // Act
        var user = User.Create(id, inputFirstName, inputLastName, email, pass, role, DateTime.UtcNow, null, status);

        // Assert
        user.Should().NotBeNull();
        user.Id.Should().Be(id);
        user.FirstName.Should().Be("Иван");
        user.LastName.Should().Be("Иванов-Сибиряк");
        user.Email.Should().Be("user@mail.ru");
        user.Status.Should().Be(Status.Active);
    }

    // 2. Негативный тест на валидацию Email
    [Theory]
    [InlineData("invalid-email")]
    [InlineData("user@.ru")]
    public void Create_WithInvalidEmail_ShouldThrowArgumentException(string invalidEmail)
    {
        // Arrange
        var (id, fName, lName, _, pass, role, status) = GetValidUserData();

        // Act
        Action act = () => User.Create(id, fName, lName, invalidEmail, pass, role, DateTime.UtcNow, null, status);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Email*"); // Проверяем, что ошибка вызвана именно почтой
    }

    // 3. Негативный тест на валидацию Имени
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("И")] // Короче 2 букв (сработает ограничение в FormatSingleWord)
    public void Create_WithInvalidFirstName_ShouldThrowArgumentException(string invalidFirstName)
    {
        // Arrange
        var (id, _, lName, email, pass, role, status) = GetValidUserData();

        // Act
        Action act = () => User.Create(id, invalidFirstName, lName, email, pass, role, DateTime.UtcNow, null, status);

        // Assert
        act.Should().Throw<ArgumentException>();
    }
}
