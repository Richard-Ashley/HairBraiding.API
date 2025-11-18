using HairBraiding.API.Data;
using HairBraiding.API.DTOs;
using HairBraiding.API.Entities;
using HairBraiding.API.Helpers;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;

namespace HairBraiding.API.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;
        private readonly TokenService _tokenService;

        public AuthService(AppDbContext db, TokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }

        public async Task<AuthResponse> RegisterAsync(DTOs.RegisterRequest req)
        {
            if (await _db.Users.AnyAsync(u => u.Email == req.Email))
                return new AuthResponse { Success = false, Message = "Email already in use." };

            var user = new User
            {
                FullName = req.FullName,
                Email = req.Email,
                PasswordHash = PasswordHasher.Hash(req.Password),
                Role = req.Role
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return new AuthResponse
            {
                Success = true,
                Token = _tokenService.GenerateToken(user),
                Role = user.Role,
                UserId = user.Id
            };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest req)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user == null || !PasswordHasher.Verify(req.Password, user.PasswordHash))
                return new AuthResponse { Success = false, Message = "Invalid credentials." };

            return new AuthResponse
            {
                Success = true,
                Token = _tokenService.GenerateToken(user),
                Role = user.Role,
                UserId = user.Id
            };
        }
    }
}
