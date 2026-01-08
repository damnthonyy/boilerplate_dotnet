using boilerplate_dotnet.Domain.Exceptions;

namespace boilerplate_dotnet.Domain.ValueObjects.User;

public record Email // on utilise record car c'est immutable
{
   public string Value { get; }
   public Email(string value)
   {
    if (!value.Contains("@") || !value.Contains(".") && string.IsNullOrWhiteSpace(value))
    {
        throw new DomainException("Email is not valid");
    }
    Value = value;
   }
   
}