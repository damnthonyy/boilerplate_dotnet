namespace boilerplate_dotnet.Application.UseCases.CreateUser;

public record CreateUserRequest(
    string Username,
    string Email,
    string Password
);