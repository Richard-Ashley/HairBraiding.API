using System.ComponentModel.DataAnnotations;

namespace HairBraiding.API.DTOs
{
    public class RegisterRequest
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

        // Optional: "Client", "Braider" or "Admin"
        public string Role { get; set; } = "Client";
    }
}
