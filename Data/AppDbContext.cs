using Microsoft.EntityFrameworkCore;
using StandupBot.Models;

namespace StandupBot.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Standup> Standups { get; set; } = null!;
    }
}