namespace HairBraiding.API.Entities
{
    public class BraiderProfile
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? Bio { get; set; }
        public int ExperienceYears { get; set; }
        public string? Location { get; set; }
        public decimal Rating { get; set; } = 0;
        public int TotalReviews { get; set; } = 0;
        public bool IsAvailable { get; set; } = true;

        public User User { get; set; }
        public ICollection<Service> Services { get; set; }
    }
}
