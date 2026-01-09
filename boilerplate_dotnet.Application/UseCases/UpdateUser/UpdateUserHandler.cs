using boilerplate_dotnet.Application.DTOs;
using boilerplate_dotnet.Application.Mappers;
using boilerplate_dotnet.Domain.Interfaces;
using boilerplate_dotnet.Domain.Exceptions;

namespace boilerplate_dotnet.Application.UseCases.UpdateUser;

public class UpdateUserHandler
{
    private readonly IUserRepository _userRepository;

    public UpdateUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponse> ExecuteAsync(UpdateUserRequest request)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);

        if (user == null)
        {
            throw new DomainException("User not found");
        }

        user.Update(request.Username);

        await _userRepository.UpdateAsync(user);

        return user.ToUserResponse();
    }
}
