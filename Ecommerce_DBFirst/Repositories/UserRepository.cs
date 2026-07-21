using Ecommerce_DBFirst.Interfaces;
using Ecommerce_DBFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_DBFirst.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly EcommerceDbFirstContext _context;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(EcommerceDbFirstContext context, ILogger<UserRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Task<List<User>> GetAllAsync()
        {
            return _context.Users
                .Include(u => u.Role)
                .OrderBy(u => u.Username)
                .ToListAsync();
        }

        public Task<User?> GetByIdAsync(int userId)
        {
            return _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public Task<User?> GetByUsernameAsync(string username)
        {
            return _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);
        }

        public Task<bool> ExistsByUsernameAsync(string username, int? excludeUserId = null)
        {
            return _context.Users
                .Where(u => u.Username == username)
                .Where(u => !excludeUserId.HasValue || u.UserId != excludeUserId.Value)
                .AnyAsync();
        }

        public async Task AddAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            _logger.LogInformation("User created successfully. UserId: {UserId}", user.UserId);
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            _logger.LogInformation("User updated successfully. UserId: {UserId}", user.UserId);
        }

        public async Task DeleteAsync(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            _logger.LogWarning("User deleted. UserId: {UserId}", user.UserId);
        }
    }
}
