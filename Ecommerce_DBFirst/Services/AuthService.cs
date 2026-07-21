using Ecommerce_DBFirst.Interfaces;
using Ecommerce_DBFirst.Models;

namespace Ecommerce_DBFirst.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserService _userService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IUserService userService, ILogger<AuthService> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        public async Task<User?> ValidateCredentialsAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            var user = await _userService.GetByUsernameAsync(username);
            if (user == null)
            {
                _logger.LogWarning("Credential validation failed. Username not found: {Username}", username);
                return null;
            }

            var isValid = PasswordHasher.VerifyPassword(password, user.SaltBase64, user.PasswordHashBase64);
            if (!isValid)
            {
                _logger.LogWarning("Credential validation failed. Invalid password for username: {Username}", username);
                return null;
            }

            _logger.LogInformation("Credential validation succeeded for username: {Username}", username);
            return user;
        }
    }
}
