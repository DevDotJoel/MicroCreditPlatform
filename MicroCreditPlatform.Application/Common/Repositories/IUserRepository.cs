using MicroCreditPlatform.Domain.Entities;

namespace MicroCreditPlatform.Application.Common.Repositories;

public interface IUserRepository
{
    Task<User> AddAsync(User user);
    Task<User?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(string nif);
}
