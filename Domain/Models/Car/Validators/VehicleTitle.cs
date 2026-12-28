using System.Buffers;

namespace Domain.Models.Car.Validators;

public class VehicleTitle
{
    private static readonly SearchValues<char> AllowedChars =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"
            + "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя"
            + "0123456789 -()/.");

    private static bool HasForbiddenSymbols(string value)
    {
        return value.AsSpan().ContainsAnyExcept(AllowedChars);
    }

    
    private static string RemovingExtraSpaces(string value) {
      
        var words = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return string.Join(' ', words);
    }

    private static string AddSpaces(string value)
    {
        value = value.Replace(" -", "-").Replace("- ", "-");
           
        return value;
    }

    private static string CheckingHyphenSpace(string value)
    {
        var hyphen = value.IndexOf('-');
        if(hyphen >= 0)
        {
            return AddSpaces(value);
        }
        return value;
    }

    public static string Create(string name)
    {
        if (HasForbiddenSymbols(name))
            throw new InvalidOperationException("Содержит запрещенные символы.");

        name = name.Trim(' ','-');

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя не может быть пустым.", nameof(name));

        if(name.Length < 3)
            throw new ArgumentException("Имя не может быть меньше 3 симвалов.", nameof(name));

        name = RemovingExtraSpaces(name);

        name = CheckingHyphenSpace(name);

        return name;
    }
}
