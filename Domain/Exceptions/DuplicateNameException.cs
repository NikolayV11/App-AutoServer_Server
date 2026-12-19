namespace Domain.Exceptions;

public class DuplicateNameException : Exception
{
    public DuplicateNameException(string name)
        : base($"Имя: '{name}' уже используется.") { }
}
