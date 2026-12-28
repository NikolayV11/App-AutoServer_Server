using Infrastructure.Entities.JobService;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.JobService;

internal class ServiceWorkConfiguration : IEntityTypeConfiguration<ServiceWorkEntity>
{
    public void Configure(EntityTypeBuilder<ServiceWorkEntity> builder)
    {
        builder.ToTable("services_work");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(s => s.Name)
            .IsUnique();

        builder.Property(s => s.Price)
            .HasPrecision(8, 2)
            .IsRequired();

        builder.Property(s => s.UpDate)
            .IsRequired();
    }
}
