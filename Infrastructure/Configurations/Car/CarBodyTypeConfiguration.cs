using Infrastructure.Entities.Car;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Car;

public class CarBodyTypeConfiguration : IEntityTypeConfiguration<CarBodyTypeEntity>
{
    public void Configure(EntityTypeBuilder<CarBodyTypeEntity> builder)
    {
        builder.ToTable("car_body_types");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(50);
    }
}
