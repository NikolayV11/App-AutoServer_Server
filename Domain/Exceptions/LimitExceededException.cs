namespace Domain.Exceptions;

public class LimitExceededException(string Message) : Exception(Message);
