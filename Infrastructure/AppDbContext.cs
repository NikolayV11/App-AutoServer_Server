using Domain.Models.Car;
using Infrastructure.Entities.Car;
using Infrastructure.Entities.Profiles;
using Infrastructure.Extensions;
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

        modelBuilder.SeedEnumTable<Generation, GenerationEntity>(
            "generations",
            g => new GenerationEntity { Id = g, Name = g.ToString() });

    }

    public DbSet<UserEntity> Users { get; set; }
    public DbSet<ClientEntity> Clients { get; set; }
    public DbSet<EmloyeeEntity> Employees { get; set; }
    public DbSet<AdminEntity> Admins { get; set; }
    public DbSet<ModelAutoEntity> Models { get; set; }
    public DbSet<GenerationEntity> Generes { get; set; }
    public DbSet<ManufacturerEntity> Manufacturers { get; set; }
    public DbSet<ModelGenerationEntity> ModelGeneration { get; set; }

}
