using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HairBraiding.API.Data;
using HairBraiding.API.Entities;

namespace HairBraiding.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BraidersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BraidersController(AppDbContext db) => _db = db;

        // Public: List all active braiders
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllBraiders()
        {
            var braiders = await _db.BraiderProfiles
                .Include(b => b.User)
                .Include(b => b.Services)
                .ToListAsync();
            return Ok(braiders);
        }

        // Public: Get single braider profile
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBraider(Guid id)
        {
            var braider = await _db.BraiderProfiles.Include(b => b.User)
                .Include(b => b.Services)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (braider == null) return NotFound("Braider not found.");
            return Ok(braider);
        }

        // Braider: Create or update their own profile
        [HttpPost]
        [Authorize(Roles = "Braider")]
        public async Task<IActionResult> UpsertProfile([FromBody] BraiderProfile profile)
        {
            var userId = Guid.Parse(User.FindFirst("sub")!.Value);
            var existing = await _db.BraiderProfiles.FirstOrDefaultAsync(b => b.UserId == userId);

            if (existing == null)
            {
                profile.UserId = userId;
                _db.BraiderProfiles.Add(profile);
            }
            else
            {
                existing.Bio = profile.Bio;
                existing.Location = profile.Location;
                existing.ExperienceYears = profile.ExperienceYears;
                existing.IsAvailable = profile.IsAvailable;
                _db.BraiderProfiles.Update(existing);
            }

            await _db.SaveChangesAsync();
            return Ok("Profile saved successfully.");
        }
    }
}
