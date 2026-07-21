using System;

namespace Ecommerce_DBFirst.Models;

public class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public int RoleId { get; set; }

    public string SaltBase64 { get; set; } = null!;

    public string PasswordHashBase64 { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }

    public virtual Role Role { get; set; } = null!;
}
