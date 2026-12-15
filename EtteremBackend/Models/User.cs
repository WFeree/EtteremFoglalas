using System.ComponentModel.DataAnnotations;

namespace EtteremBackend.Models
{
    public enum UserRole
    {
        Guest,
        Waiter,
        Admin
    }
    public class User
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Email megadása kötelező!")]
        [MaxLength(255)]
        public string Email { get; set; } = "";
        [Required(ErrorMessage = "Jelszó megadása kötelező")]
        public string PasswordHash { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public UserRole Role { get; set; } = UserRole.Guest;
    }
}
