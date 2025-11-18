using HairBraiding.API.Data;
using HairBraiding.API.DTOs;
using HairBraiding.API.Entities;
using HairBraiding.API.Services;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HairBraiding.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public AppointmentsController(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpPost]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> CreateAppointment(AppointmentCreateDto dto)
        {
            var appointment = new Appointment
            {
                ClientId = dto.ClientId,
                ServiceId = dto.ServiceId,
                ScheduledAt = dto.ScheduledAt,
                Notes = dto.Notes
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            var service = await _context.Services
                .Include(s => s.Braider)
                .ThenInclude(b => b.User)
                .FirstOrDefaultAsync(s => s.Id == dto.ServiceId);

            if (service?.Braider?.User?.Email != null)
            {
                // Enqueue email as background job
                BackgroundJob.Enqueue<IEmailService>(emailService =>
                    emailService.SendEmailAsync(
                        service.Braider.User.Email,
                        "New Appointment Request",
                        $"You have a new appointment request for {service.Name} on {dto.ScheduledAt}."
                    ));
            }

            return Ok(new { Message = "Appointment created and email queued." });
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Braider")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromQuery] string status)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Client)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null) return NotFound();

            appointment.Status = status;
            await _context.SaveChangesAsync();

            if (appointment.Client?.Email != null)
            {
                // Queue email notification to client
                BackgroundJob.Enqueue<IEmailService>(emailService =>
                    emailService.SendEmailAsync(
                        appointment.Client.Email,
                        "Appointment Update",
                        $"Your appointment has been {status.ToLower()}."
                    ));
            }

            return Ok(new { Message = "Status updated and notification queued." });
        }
    }

}
