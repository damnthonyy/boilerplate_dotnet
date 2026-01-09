using boilerplate_dotnet.Domain.Entities;

namespace boilerplate_dotnet.Domain.Interfaces;

public interface IUserRepository
{
    Task<bool> ExistByEmailAsync(string email);
    Task<User?> GetByIdAsync(Guid id);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(User user);
}