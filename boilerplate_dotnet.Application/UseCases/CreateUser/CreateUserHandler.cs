using boilerplate_dotnet.Domain.Exceptions;
using boilerplate_dotnet.Domain.ValueObjects.User;
using boilerplate_dotnet.Domain.Interfaces;
using boilerplate_dotnet.Application.UseCases.CreateUser;
using boilerplate_dotnet.Domain.Entities;

public class CreateUserHandler
{
    private readonly IUserRepository _userRepository;

    public CreateUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task ExecuteAsync(CreateUserRequest request)
    {
        // Check if user already exists
        var existingUser = await _userRepository.ExistByEmailAsync(request.Email);
        if(existingUser)
        {
            throw new DomainException("User already exists");
        }

        // Create value objects
        var emailVo = new Email(request.Email);
        var passwordVo = new Password(request.Password);

        // Create user
        var user = new User(emailVo, passwordVo, request.Username);

        // Save user
        await _userRepository.AddAsync(user);
    }

}