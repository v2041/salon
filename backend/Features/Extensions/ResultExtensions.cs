using Domain.Abstractions;
using Domain.Enums;

namespace Features.Extensions;

public static class ResultExtensions
{
    public static IResult ToProblemDetails(this Result result)
    {
        if (result == Result.Success)
            throw new InvalidOperationException("Нельзя преобразовать успешный Result в ProblemDetails.");

        var error = result.Error!;

        var (statusCode, title) = error.Type switch
        {
            ErrorType.Validation => (StatusCodes.Status400BadRequest, "Validation Error"),
            ErrorType.NotFound => (StatusCodes.Status404NotFound, "Not Found"),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
            _ => (StatusCodes.Status500InternalServerError, "Server Error")
        };
        return Results.Problem
        (
            statusCode: statusCode,
            title: title,
            detail: error.Message
        );
    }
}