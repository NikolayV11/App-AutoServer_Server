using System.Buffers;

namespace Domain.Models.Car.Validators;

public class NameModel
{
    private static readonly SearchValues<char> AllowedChars =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"
            + "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя"
            + "0123456789 -");

    public string Value { get; private set; } = string.Empty;
    private NameModel(string value)
    {
        Value = value;
    }

    private static bool HasForbiddenSymbols(string value)
    {
        return value.AsSpan().ContainsAnyExcept(AllowedChars);
    }

    
    private static string RemovingExtraSpaces(string value) {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Имя не может быть пустым.", nameof(value));

        var words = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return string.Join(' ', words);
    }

    public static NameModel Create(string name)
    {
        if (HasForbiddenSymbols(name))
            throw new InvalidOperationException("Содержит запрещенные символы.");

        name = RemovingExtraSpaces(name);
        
        return new NameModel(name);
    }
}
