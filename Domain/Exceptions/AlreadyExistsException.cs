namespace Domain.Exceptions;

public class AlreadyExistsException(string Message) : Exception(Message);
{
}
