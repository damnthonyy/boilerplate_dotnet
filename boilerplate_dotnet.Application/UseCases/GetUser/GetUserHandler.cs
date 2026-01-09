using boilerplate_dotnet.Application.DTOs;
using boilerplate_dotnet.Application.Mappers;
using boilerplate_dotnet.Domain.Interfaces;
using boilerplate_dotnet.Domain.Exceptions;

namespace boilerplate_dotnet.Application.UseCases.GetUser;

public class GetUserHandler
{
    private readonly IUserRepository _userRepository;

    public GetUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponse> ExecuteAsync(GetUserQuery query)
    {
        var user = await _userRepository.GetByIdAsync(query.UserId);

        if (user == null)
        {
            throw new DomainException("User not found");
        }

        return user.ToUserResponse();
    }
}
