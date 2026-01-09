namespace boilerplate_dotnet.Application.DTOs;

public record UserResponse(
    Guid Id,
    string Username,
    string Email
);