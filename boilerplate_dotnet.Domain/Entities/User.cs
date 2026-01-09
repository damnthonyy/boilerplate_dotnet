using System.Linq;
using boilerplate_dotnet.Domain.Exceptions;
using boilerplate_dotnet.Domain.ValueObjects.User;

namespace boilerplate_dotnet.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public Email Email { get; private set; }
    public Password Password { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }


    public User( Email email, Password password, string username)
    {
        Id = Guid.NewGuid(); 
        Email = email;
        Password = password;
        Username = username;
        CreatedAt = DateTime.Now;
        UpdatedAt = DateTime.Now;
    }

    public void Update(string username)
    {
        Username = username;
        UpdatedAt = DateTime.Now;
    }
}
