using MicroCreditPlatform.Application.Common.Repositories;
using MicroCreditPlatform.Domain.Entities;
using MicroCreditPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MicroCreditPlatform.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly MicroCreditContext _context;

    public UserRepository(MicroCreditContext context)
    {
        _context = context;
    }

    public async Task<User> AddAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<bool> ExistsAsync(string nif)
    {
        return await _context.Users.AnyAsync(u => u.Nif == nif);
    }
}
