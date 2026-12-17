using System.ComponentModel.DataAnnotations;

namespace WebsiteBanGiay.Models.Entities;

public class User
{
    public int UserId { get; set; }
    [MaxLength(100)] public string FullName { get; set; } = "";
    [MaxLength(150)] public string Email { get; set; } = "";
    [MaxLength(255)] public string PasswordHash { get; set; } = "";
    [MaxLength(15)] public string Phone { get; set; } = "";
    [MaxLength(255)] public string? Address { get; set; }
    [MaxLength(20)] public string Role { get; set; } = Roles.Customer;
    public bool IsActive { get; set; } = true;
    [MaxLength(100)] public string? ResetToken { get; set; }
    public DateTime? ResetTokenExpiry { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public static class Roles
{
    public const string Customer = "Customer";
    public const string Admin = "Admin";
}
