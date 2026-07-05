using AiDevPlatform.Application.Interfaces;
using AiDevPlatform.Domain.Entities;
using AiDevPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AiDevPlatform.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email)
        => await DbSet.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<bool> EmailExistsAsync(string email)
        => await DbSet.AnyAsync(u => u.Email == email);
}
