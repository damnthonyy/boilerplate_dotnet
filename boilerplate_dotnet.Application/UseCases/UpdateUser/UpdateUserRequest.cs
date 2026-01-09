namespace boilerplate_dotnet.Application.UseCases.UpdateUser;

public record UpdateUserRequest(
    Guid Id,
    string Username
);
