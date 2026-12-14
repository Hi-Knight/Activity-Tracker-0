using Microsoft.EntityFrameworkCore;
namespace ActivityTracker.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext (DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        public DbSet<DbSets> DbSetsSets {get; set;}
    }
}
