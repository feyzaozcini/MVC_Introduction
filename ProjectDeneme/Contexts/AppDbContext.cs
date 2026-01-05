using Microsoft.EntityFrameworkCore;
using ProjectDeneme.Data;
using ProjectDeneme.Models.Entities;

namespace ProjectDeneme.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Seed();
        }
        public DbSet<Category> Categories { get; set; }
    }
}
