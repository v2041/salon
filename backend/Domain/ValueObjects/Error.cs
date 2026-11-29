using Domain.Enums;

namespace Domain.ValueObjects;

public record Error(string Message, ErrorType Type);