using Microsoft.EntityFrameworkCore;
using TicketBooker.Models;

namespace TicketBooker.Repositories
{
    public class AppDbContext : DbContext
    {
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Place> Places { get; set; }
        public DbSet<Ticket> Tickets { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }
    }
}
