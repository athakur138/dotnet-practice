using System.ComponentModel.DataAnnotations;

namespace Ecommerce_DBFirst.ViewModels
{
    public class UserEditVM
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string DisplayName { get; set; } = string.Empty;

        [Required]
        public int RoleId { get; set; }

        public bool IsActive { get; set; }
    }
}
