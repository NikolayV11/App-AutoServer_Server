using System.Diagnostics.CodeAnalysis;

namespace Domain.Models;

public class Result<T>
{
    public T? Value { get; }
    public string? Message { get; }

    [MemberNotNullWhen(true, nameof(Value))]
    [MemberNotNullWhen(false, nameof(Message))]
    public bool IsSuccess { get; }

    private Result(T value)
    {
        Value = value;
        IsSuccess = true;
    }

    private Result(string message)
    {
        Message = message;
        IsSuccess = false;
    }

    public static Result<T> Success(T value)
    {
        return new Result<T>(value);
    }

    public static Result<T> Failure(string message)
    {
        return new Result<T>(message);
    }
}
