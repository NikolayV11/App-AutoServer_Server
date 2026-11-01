namespace Domain.Models.Users.Validations;

public static class ValidatorEmail
{
    public static string ValidateAndFormatEmail(string email)
    {
        // 1. Базовая проверка на пустоту
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email не может быть пустым.");
        }

        string trimmedEmail = email.Trim();

        // 2. Делим строку по символу '@'
        string[] parts = trimmedEmail.ToLower().Split('@');

        if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
        {
            throw new ArgumentException("Email должен содержать один символ '@' с текстом до и после него.");
        }

        string domainPart = parts[1];

        // 3. Делим доменную часть по символу точки '.'
        string[] domainParts = domainPart.Split('.');

        if (domainParts.Length < 2)
        {
            throw new ArgumentException("Email: Доменная часть должна содержать точку (например, '.ru' или '.com').");
        }

        // 🔥 ИСПРАВЛЕНИЕ ДЛЯ "user@.ru": Проверяем, чтобы ни одна часть домена не была пустой
        foreach (var part in domainParts)
        {
            if (string.IsNullOrWhiteSpace(part))
            {
                throw new ArgumentException("Email содержит некорректный домен (пустые элементы между точками).");
            }
        }

        // 🔥 ИСПРАВЛЕНИЕ ДЛЯ "user@mail.": Добавили слово "Email" в сообщение
        string lastDomainZone = domainParts[domainParts.Length - 1];
        if (string.IsNullOrWhiteSpace(lastDomainZone))
        {
            throw new ArgumentException("Email содержит некорректную доменную зону после точки.");
        }

        return trimmedEmail.ToLower();
    }
}
