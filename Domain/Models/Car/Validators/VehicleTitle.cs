using System.Buffers;
using System.Collections.Immutable;
using System.Xml.Linq;

namespace Domain.Models.Car.Validators;

public class VehicleTitle
{
    private static readonly SearchValues<char> AllowedChars =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"
            + "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя"
            + "0123456789 -");

    public string Value { get; private set; } = string.Empty;
    private VehicleTitle(string value)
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

    private static string AddSpaces(string value, int index)
    {
        if ((value[index + 1] == ' ') && (value[index - 1] != ' '))
            { 
                value = $"{value.Substring(0, index)} {value.Substring(index)}";
            }
        if ((value[index + 1] != ' ') && (value[index - 1] == ' '))
            {
                value = $"{value.Substring(0, index - 1)}{value.Substring(index)}";
            }
           
        return value;
    }

    private static string CheckingHyphenSpace(string value)
    {
        var hyphen = value.IndexOf('-');
        if(hyphen >= 0)
        {
            return AddSpaces(value, hyphen);
        }
        return value;
    }

    public static VehicleTitle Create(string name)
    {
        if (HasForbiddenSymbols(name))
            throw new InvalidOperationException("Содержит запрещенные символы.");

        name = name.Trim(' ','-');

        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("Имя не может состоять только из дефисов.", nameof(name));

        name = RemovingExtraSpaces(name);

        name = CheckingHyphenSpace(name);
       
        return new VehicleTitle(name);
    }
}
