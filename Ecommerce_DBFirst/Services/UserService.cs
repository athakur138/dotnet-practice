using Ecommerce_DBFirst.Interfaces;
using Ecommerce_DBFirst.Models;
using Ecommerce_DBFirst.ViewModels;

namespace Ecommerce_DBFirst.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly ILogger<UserService> _logger;

        public UserService(IUserRepository userRepository, IRoleRepository roleRepository, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _logger = logger;
        }

        public Task<User?> GetByUsernameAsync(string username)
        {
            _logger.LogInformation("Fetching user by username: {Username}", username);
            return _userRepository.GetByUsernameAsync(username);
        }

        public Task<List<User>> GetAllUsersAsync()
        {
            return _userRepository.GetAllAsync();
        }

        public Task<User?> GetByIdAsync(int id)
        {
            return _userRepository.GetByIdAsync(id);
        }

        public Task<List<Role>> GetRolesAsync()
        {
            return _roleRepository.GetAllAsync();
        }

        public async Task<(bool Success, string? Error)> CreateUserAsync(UserCreateVM vm)
        {
            if (await _userRepository.ExistsByUsernameAsync(vm.Username))
            {
                _logger.LogWarning("Create user failed. Username already exists: {Username}", vm.Username);
                return (false, "A user with this username already exists.");
            }

            var role = await _roleRepository.GetByIdAsync(vm.RoleId);
            if (role == null)
            {
                _logger.LogWarning("Create user failed. Invalid RoleId: {RoleId}", vm.RoleId);
                return (false, "Selected role does not exist.");
            }

            var (saltBase64, hashBase64) = PasswordHasher.CreateHash(vm.Password);
            var user = new User
            {
                Username = vm.Username,
                DisplayName = vm.DisplayName,
                RoleId = vm.RoleId,
                IsActive = vm.IsActive,
                SaltBase64 = saltBase64,
                PasswordHashBase64 = hashBase64,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> UpdateUserAsync(UserEditVM vm)
        {
            var user = await _userRepository.GetByIdAsync(vm.UserId);
            if (user == null)
            {
                _logger.LogWarning("Update user failed. UserId not found: {UserId}", vm.UserId);
                return (false, "User not found.");
            }

            var role = await _roleRepository.GetByIdAsync(vm.RoleId);
            if (role == null)
            {
                _logger.LogWarning("Update user failed. Invalid RoleId: {RoleId}", vm.RoleId);
                return (false, "Selected role does not exist.");
            }

            user.DisplayName = vm.DisplayName;
            user.RoleId = vm.RoleId;
            user.IsActive = vm.IsActive;

            await _userRepository.UpdateAsync(user);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> ResetPasswordAsync(ResetPasswordVM vm)
        {
            var user = await _userRepository.GetByIdAsync(vm.UserId);
            if (user == null)
            {
                _logger.LogWarning("Reset password failed. UserId not found: {UserId}", vm.UserId);
                return (false, "User not found.");
            }

            var (saltBase64, hashBase64) = PasswordHasher.CreateHash(vm.NewPassword);
            user.SaltBase64 = saltBase64;
            user.PasswordHashBase64 = hashBase64;

            await _userRepository.UpdateAsync(user);
            _logger.LogInformation("Password reset for UserId: {UserId}", user.UserId);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> SetActiveStatusAsync(int userId, bool isActive, string? currentUsername)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("Set active status failed. UserId not found: {UserId}", userId);
                return (false, "User not found.");
            }

            if (!isActive && IsSelf(user, currentUsername))
            {
                _logger.LogWarning("Blocked self-disable attempt. UserId: {UserId}", userId);
                return (false, "You cannot disable your own account.");
            }

            user.IsActive = isActive;
            await _userRepository.UpdateAsync(user);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> DeleteUserAsync(int userId, string? currentUsername)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("Delete user failed. UserId not found: {UserId}", userId);
                return (false, "User not found.");
            }

            if (IsSelf(user, currentUsername))
            {
                _logger.LogWarning("Blocked self-delete attempt. UserId: {UserId}", userId);
                return (false, "You cannot delete your own account.");
            }

            await _userRepository.DeleteAsync(user);
            return (true, null);
        }

        private static bool IsSelf(User user, string? currentUsername)
        {
            return !string.IsNullOrWhiteSpace(currentUsername) &&
                   string.Equals(user.Username, currentUsername, StringComparison.OrdinalIgnoreCase);
        }
    }
}
