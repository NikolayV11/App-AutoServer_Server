using Infrastructure.Entities.Car;
using Infrastructure.Entities.Profiles;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }

    public DbSet<UserEntity> Users { get; set; }
    public DbSet<ClientEntity> Clients { get; set; }
    public DbSet<EmloyeeEntity> Employees { get; set; }
    public DbSet<AdminEntity> Admins { get; set; }
    public DbSet<ManufacturerEntity> Manufacturers { get; set; }
}
