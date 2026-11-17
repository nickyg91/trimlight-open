using Trimlight.Models.Enums;

namespace Trimlight.Application.Exceptions;

public class TrimlightApiErrorException(string message, Code code) : Exception(message)
{
    public Code ErrorCode { get; } = code;
}