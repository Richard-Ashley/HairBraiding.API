using System.ComponentModel.DataAnnotations;

namespace HairBraiding.API.Entities
{
    public class User
    {
        [Key] public Guid Id { get; set; }
        [Required] public string FullName { get; set; }
        [Required, EmailAddress] public string Email { get; set; }
        [Required] public string PasswordHash { get; set; }
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = "Client"; // Client | Braider | Admin
        public string? ProfileImageUrl { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public DateTime? LastLogin { get; set; }

        public BraiderProfile? BraiderProfile { get; set; }
    }
}
