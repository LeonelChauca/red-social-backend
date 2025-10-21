using Microsoft.EntityFrameworkCore;
using red_social_backend.Core.Domain.Entities;

namespace red_social_backend.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Persona> Personas => Set<Persona>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(u => u.Persona)
                .WithOne(p => p.User)
                .HasForeignKey<User>(u => u.IdPersona)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}
