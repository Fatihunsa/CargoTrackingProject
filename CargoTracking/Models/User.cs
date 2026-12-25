using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CargoTracking.Models
{
    [Index(nameof(Username), IsUnique = true)]
    [Index(nameof(Email), IsUnique = true)]
    public class User
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        // Şifrenin kendisi saklanmaz, yalnızca hash ve salt (Base64) saklanır.
        public string PasswordHash { get; set; } = string.Empty;
        public string PasswordSalt { get; set; } = string.Empty;

        public string Role { get; set; } = "Customer";
    }
}
