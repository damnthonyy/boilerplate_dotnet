using boilerplate_dotnet.Domain.Entities;

namespace boilerplate_dotnet.Domain.Interfaces;

public interface IUserRepository
{
    Task<bool> ExistByEmailAsync(string email);
    Task AddAsync(User user);
    Task<User> CreateUserAsync(User user);
    Task<User> UpdateUserAsync(int id, User user);
    Task<User> DeleteUserAsync(int id);
}