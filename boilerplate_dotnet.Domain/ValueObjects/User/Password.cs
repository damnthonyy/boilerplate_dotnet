namespace boilerplate_dotnet.Domain.ValueObjects.User;
using boilerplate_dotnet.Domain.Exceptions;

public record Password
{
    public string Value { get; }
    public Password(string value)
    {
        if (value.Length < 12)
            throw new DomainException("Password must be at least 12 characters long");

        if (!value.Any(char.IsUpper))
            throw new DomainException("Password must contain at least one uppercase letter");

        if (!value.Any(char.IsDigit))
            throw new DomainException("Password must contain at least one digit");

        if (value.All(char.IsLetterOrDigit))
            throw new DomainException("Password must contain at least one special character");

        Value = value;
    }
}