namespace HairBraiding.API.Entities
{
    public class Service
    {
        public Guid Id { get; set; }
        public Guid BraiderId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;

        public BraiderProfile Braider { get; set; }
    }
}
