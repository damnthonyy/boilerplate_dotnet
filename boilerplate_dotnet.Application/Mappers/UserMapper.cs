namespace boilerplate_dotnet.Application.Mappers;

using boilerplate_dotnet.Domain.Entities;
using boilerplate_dotnet.Application.DTOs;

public static class UserMapper
{
    public static UserResponse ToUserResponse(this User user)
    {
        return new UserResponse(user.Id, user.Username, user.Email.Value);
    }
}
