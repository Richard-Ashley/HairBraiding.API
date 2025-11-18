using HairBraiding.API.Entities;
using HairBraiding.API.Entities.HairBraiding.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace HairBraiding.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<BraiderProfile> BraiderProfiles => Set<BraiderProfile>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Message> Messages => Set<Message>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasOne(u => u.BraiderProfile)
                .WithOne(p => p.User)
                .HasForeignKey<BraiderProfile>(p => p.UserId);

            // Normalize table & column names to lowercase
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                entity.SetTableName(entity.GetTableName()!.ToLower());

                foreach (var prop in entity.GetProperties())
                    prop.SetColumnName(prop.GetColumnName()!.ToLower());
            }
        }
    }
}
