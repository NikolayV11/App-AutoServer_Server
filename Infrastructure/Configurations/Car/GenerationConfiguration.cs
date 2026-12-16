using Infrastructure.Entities.Car;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Car;

public class GenerationConfiguration : IEntityTypeConfiguration<GenerationEntity>
{
    public void Configure(EntityTypeBuilder<GenerationEntity> builder)
    {
        builder.ToTable("generations");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Id)
            .ValueGeneratedNever();

        builder.Property(g => g.Name)
            .HasMaxLength(50)
            .IsRequired();
    }
}
