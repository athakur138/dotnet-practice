using Ecommerce_DBFirst.Models;

namespace Ecommerce_DBFirst.Interfaces
{
    public interface IRoleRepository
    {
        Task<List<Role>> GetAllAsync();
        Task<Role?> GetByIdAsync(int roleId);
    }
}
