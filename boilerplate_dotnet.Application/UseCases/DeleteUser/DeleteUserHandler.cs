using boilerplate_dotnet.Domain.Interfaces;
using boilerplate_dotnet.Domain.Exceptions;

namespace boilerplate_dotnet.Application.UseCases.DeleteUser;

public class DeleteUserHandler
{
    private readonly IUserRepository _userRepository;

    public DeleteUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task ExecuteAsync(DeleteUserRequest request)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);

        if (user == null)
        {
            throw new DomainException("User not found");
        }

        await _userRepository.DeleteAsync(user);
    }
}
