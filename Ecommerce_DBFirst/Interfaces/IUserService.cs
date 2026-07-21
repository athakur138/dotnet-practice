using Ecommerce_DBFirst.Models;
using Ecommerce_DBFirst.ViewModels;

namespace Ecommerce_DBFirst.Interfaces
{
    public interface IUserService
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetByIdAsync(int id);
        Task<List<Role>> GetRolesAsync();
        Task<(bool Success, string? Error)> CreateUserAsync(UserCreateVM vm);
        Task<(bool Success, string? Error)> UpdateUserAsync(UserEditVM vm);
        Task<(bool Success, string? Error)> ResetPasswordAsync(ResetPasswordVM vm);
        Task<(bool Success, string? Error)> SetActiveStatusAsync(int userId, bool isActive, string? currentUsername);
        Task<(bool Success, string? Error)> DeleteUserAsync(int userId, string? currentUsername);
    }
}
