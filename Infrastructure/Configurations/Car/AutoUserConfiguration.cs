using Infrastructure.Entities.Car;
using Infrastructure.Entities.Profiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Car;

internal class AutoUserConfiguration : IEntityTypeConfiguration<AutoUserEntity>
{
    public void Configure(EntityTypeBuilder<AutoUserEntity> builder)
    {
        builder.ToTable("auto_users");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.VIN)
            .IsRequired()
            .HasMaxLength(17);

        builder.Property(a => a.NumberAuto)
            .IsRequired()
            .HasMaxLength(9);

        builder.HasIndex(a => new
        {
            a.VIN, a.ClientId
        })
            .IsUnique();

        builder.HasIndex(a => a.NumberAuto)
            .IsUnique();

        builder.Property(a => a.Color)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasOne<ClientEntity>()
            .WithMany()
            .HasForeignKey(a => a.ClientId)
            .HasPrincipalKey(c => c.Id)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ModelGenerationEntity>()
            .WithMany()
            .HasForeignKey(a => a.ModelGenerationId)
            .HasPrincipalKey(g => g.Id)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<CarBodyTypeEntity>()
            .WithMany()
            .HasForeignKey(a => a.CarBodyType)
            .HasPrincipalKey(c => c.Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<RegionEntity>()
            .WithMany()
            .HasForeignKey(a => a.Region)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
