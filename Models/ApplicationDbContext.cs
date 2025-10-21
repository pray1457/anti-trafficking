using Microsoft.EntityFrameworkCore;
using HotspotAndTips.Helpers;

namespace HotspotAndTips.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserTips> UserTips { get; set; }

        public DbSet<State> States { get; set; } // Add this DbSet for State

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Call the base implementation first

            Helpers.StateData.Seed(modelBuilder); // Then seed the data
        }
    }
}


