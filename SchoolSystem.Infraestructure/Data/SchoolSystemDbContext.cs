using Microsoft.EntityFrameworkCore;
using SchoolSystem.Domain.Entities;

namespace SchoolSystem.Infraestructure.Data
{
  public class SchoolSystemDbContext : DbContext
  {
    public SchoolSystemDbContext(DbContextOptions<SchoolSystemDbContext> options) : base(options) { }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<User>()
        .HasKey(x => x.Id);
      modelBuilder.Entity<Role>()
        .HasKey(x => x.Id);

    }
  }
}
