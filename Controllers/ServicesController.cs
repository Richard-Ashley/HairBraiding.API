using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HairBraiding.API.Data;
using HairBraiding.API.Entities;

namespace HairBraiding.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ServicesController(AppDbContext db) => _db = db;

        // Public: get all services or by braider
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll([FromQuery] Guid? braiderId)
        {
            var query = _db.Services.Include(s => s.Braider).AsQueryable();

            if (braiderId.HasValue)
                query = query.Where(s => s.BraiderId == braiderId);

            var services = await query.ToListAsync();
            return Ok(services);
        }

        // Braider: create new service
        [HttpPost]
        [Authorize(Roles = "Braider")]
        public async Task<IActionResult> Create(Service service)
        {
            var userId = Guid.Parse(User.FindFirst("sub")!.Value);
            var braider = await _db.BraiderProfiles.FirstOrDefaultAsync(b => b.UserId == userId);
            if (braider == null) return BadRequest("Braider profile not found.");

            service.BraiderId = braider.Id;
            _db.Services.Add(service);
            await _db.SaveChangesAsync();
            return Ok(service);
        }

        // Braider: update service
        [HttpPut("{id}")]
        [Authorize(Roles = "Braider")]
        public async Task<IActionResult> Update(Guid id, Service updated)
        {
            var service = await _db.Services.FindAsync(id);
            if (service == null) return NotFound();

            var userId = Guid.Parse(User.FindFirst("sub")!.Value);
            var braider = await _db.BraiderProfiles.FirstOrDefaultAsync(b => b.UserId == userId);
            if (service.BraiderId != braider!.Id) return Forbid();

            service.Name = updated.Name;
            service.Description = updated.Description;
            service.Price = updated.Price;
            service.DurationMinutes = updated.DurationMinutes;

            _db.Services.Update(service);
            await _db.SaveChangesAsync();
            return Ok(service);
        }

        // Braider: delete service
        [HttpDelete("{id}")]
        [Authorize(Roles = "Braider")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var service = await _db.Services.FindAsync(id);
            if (service == null) return NotFound();

            var userId = Guid.Parse(User.FindFirst("sub")!.Value);
            var braider = await _db.BraiderProfiles.FirstOrDefaultAsync(b => b.UserId == userId);
            if (service.BraiderId != braider!.Id) return Forbid();

            _db.Services.Remove(service);
            await _db.SaveChangesAsync();
            return Ok("Service deleted successfully.");
        }
    }
}
