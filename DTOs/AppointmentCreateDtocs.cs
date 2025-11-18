namespace HairBraiding.API.DTOs
{
    public class AppointmentCreateDto
    {
        public Guid ClientId { get; set; }
        public Guid ServiceId { get; set; }
        public DateTime ScheduledAt { get; set; }
        public string? Notes { get; set; }
    }
}
