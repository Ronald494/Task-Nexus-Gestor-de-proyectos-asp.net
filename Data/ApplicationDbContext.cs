using Microsoft.EntityFrameworkCore;
namespace TaskNexus.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        // DbSet for Projects
        public DbSet<TaskNexus.Models.Project> Projects { get; set; }

    }
}
