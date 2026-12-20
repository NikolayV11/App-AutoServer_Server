using System.Text.RegularExpressions;

namespace Domain.Models.Car.Validators;

public static class NumberAuto
{
    private const string AllowedLetters = "АВЕКМНОРСТУХABEKMHOPCTYX";
    private static readonly Regex StandardPlateRegex = new(
        $"^[{AllowedLetters}](?!000)[0-9]{{3}}[{AllowedLetters}]{{2}}(?!000?$)[0-9]{{2,3}}$",
        RegexOptions.Compiled);

    public static string Validate(string? plate)
    {
        if (string.IsNullOrWhiteSpace(plate))
            throw new ArgumentNullException(nameof(plate), "Номер не может быть пустым.");

        string normalized = Normalize(plate);

        if (!StandardPlateRegex.IsMatch(normalized))
            throw new ArgumentException("Неверный формат госномера.");

        return normalized;
    }

    private static string Normalize(string plate)
    {
        return plate.Replace(" ", "")
            .ToUpperInvariant()
            .Replace('A', 'А')
            .Replace('B', 'В')
            .Replace('E', 'Е')
            .Replace('K', 'К')
            .Replace('M', 'М')
            .Replace('H', 'Н')
            .Replace('O', 'О')
            .Replace('P', 'Р')
            .Replace('C', 'С')
            .Replace('T', 'Т')
            .Replace('Y', 'У')
            .Replace('X', 'Х');
    }
}
