namespace HairBraiding.API.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace HairBraiding.API.Entities
    {

        public class Review
        {
            public Guid Id { get; set; } = Guid.NewGuid();
            public Guid AppointmentId { get; set; }

            [Range(1, 5)]
            public int Rating { get; set; }
            public string? Comment { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public Appointment? Appointment { get; set; }
        }
    }

}
