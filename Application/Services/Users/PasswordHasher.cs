using BCrypt.Net;
using Domain.Abstractions.Services;

namespace Application.Services.Users;

public class PasswordHasher : IPasswordHasher
{
    // Метод превращает чистый пароль в безопасный хэш с солью
    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentNullException(nameof(password), "Пароль не может быть пустым.");

        // BCrypt автоматически генерирует уникальную соль для каждого пароля
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    // Метод проверяет, соответствует ли чистый пароль хэшу из базы данных
    public bool VerifyPassword(string password, string hashedPassword)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hashedPassword))
            return false;

        // BCrypt извлекает соль из хэша и безопасно сравнивает значения
        return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
    }
}
