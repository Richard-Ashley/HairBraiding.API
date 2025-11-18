namespace HairBraiding.API.DTOs
{
    public class AuthResponse
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}
