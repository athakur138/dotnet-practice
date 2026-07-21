using Ecommerce_DBFirst.Interfaces;
using Ecommerce_DBFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_DBFirst.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly EcommerceDbFirstContext _context;

        public RoleRepository(EcommerceDbFirstContext context)
        {
            _context = context;
        }

        public Task<List<Role>> GetAllAsync()
        {
            return _context.Roles.OrderBy(r => r.RoleName).ToListAsync();
        }

        public Task<Role?> GetByIdAsync(int roleId)
        {
            return _context.Roles.FirstOrDefaultAsync(r => r.RoleId == roleId);
        }
    }
}
