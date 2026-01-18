using bilet4.Models;
using Microsoft.EntityFrameworkCore;

namespace bilet4.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Profession> Professions { get; set; }

    }
}
