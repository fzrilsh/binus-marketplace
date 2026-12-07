namespace BinusMarketplace.Api.Services;

public class ValidationException : Exception
{
    public Dictionary<string, string>? Errors { get; }

    public ValidationException(string message, Dictionary<string, string>? errors = null) : base(message)
    {
        Errors = errors;
    }
}

public class ConflictException : Exception
{
    public string Code { get; }

    public ConflictException(string code, string message) : base(message)
    {
        Code = code;
    }
}

public class UnauthorizedException : Exception
{
    public string Code { get; }

    public UnauthorizedException(string code, string message) : base(message)
    {
        Code = code;
    }
}

public class ForbiddenException : Exception
{
    public string Code { get; }

    public ForbiddenException(string code, string message) : base(message)
    {
        Code = code;
    }
}

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

public class TooManyRequestsException : Exception
{
    public string Code { get; }

    public TooManyRequestsException(string code, string message) : base(message)
    {
        Code = code;
    }
}
