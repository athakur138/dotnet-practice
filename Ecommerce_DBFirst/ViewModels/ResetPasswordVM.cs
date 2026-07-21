using System.ComponentModel.DataAnnotations;

namespace Ecommerce_DBFirst.ViewModels
{
    public class ResetPasswordVM
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
