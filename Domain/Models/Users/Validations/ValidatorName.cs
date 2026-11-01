using System;

namespace Domain.Models.Users.Validations;

public static class ValidatorName
{
    // Одинаковый текст ошибки, так как этот метод теперь универсален
    public static string ValidateAndFormatLastName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name), "Фамилия не должна быть пустой");

        return ProcessCompoundName(name);
    }

    public static string ValidateAndFormatFirstName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name), "Имя не должно быть пустым");

        return ProcessCompoundName(name);
    }

    // Универсальный метод обработки пробелов
    private static string ProcessCompoundName(string name)
    {
        name = name.Trim();

        // StringSplitOptions.RemoveEmptyEntries защищает от двойных пробелов
        var array = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < array.Length; i++)
        {
            array[i] = NameWithHyphenToUpper(array[i]);
        }

        return string.Join(" ", array);
    }

    // Ваш метод обработки дефисов (переименован для ясности)
    private static string NameWithHyphenToUpper(string name)
    {
        if (name.Contains("-"))
        {
            var subArray = name.Split('-', StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < subArray.Length; i++)
            {
                subArray[i] = FormatSingleWord(subArray[i]);
            }

            return string.Join("-", subArray);
        }

        return FormatSingleWord(name);
    }

    // Ваш метод форматирования одного чистого слова
    private static string FormatSingleWord(string word)
    {
        if (word.Length < 2)
            throw new ArgumentException("Слово не должно быть короче 2 букв.", nameof(word));

        var array = word.ToCharArray();
        array[0] = char.ToUpper(array[0]);
        for (int i = 1; i < array.Length; i++)
        {
            array[i] = char.ToLower(array[i]);
        }

        return new string(array);
    }
}
