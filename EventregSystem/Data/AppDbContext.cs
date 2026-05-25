using Microsoft.EntityFrameworkCore;
using EventregSystem.Models;

namespace EventregSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }

        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Participant> Participants { get; set; }
    }
}