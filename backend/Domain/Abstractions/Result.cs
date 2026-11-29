using Domain.ValueObjects;

namespace Domain.Abstractions;

public class Result(Error? error = null)
{
    public Error? Error { get;} = error;
    public bool IsSuccess => Error == null;
    public bool IsFailure => !IsSuccess;
    public static Result Success { get; } = new();

    public static implicit operator Result(Error error)
    {
        return new Result(error);
    }
}
public class Result<T> : Result
{

    public T? Value { get;}

    public Result(T value)
    {
        Value = value;
    }
    
    public Result(Error error)
    :base(error ?? throw new ArgumentNullException(nameof(error)))
    {
        Value = default;
    }

    public static implicit operator Result<T>(Error error)
    {
        return new Result<T>(error);
    }

    public static implicit operator Result<T>(T value)
    {
        return new Result<T>(value);
    }
}