using Ecommerce_DBFirst.Models;

namespace Ecommerce_DBFirst.Interfaces
{
    public interface IAuthService
    {
        Task<User?> ValidateCredentialsAsync(string username, string password);
    }
}
