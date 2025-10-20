using Microsoft.EntityFrameworkCore;
using MyTaskApplication.Model;

namespace MyTaskApplication.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Your configuration here
        }
    }
}
