using Microsoft.EntityFrameworkCore;
using Infrastructure.Entities.Profiles;
namespace Infrastructure.Configurations.Users;

public class EmloyeeConfiguration : IEntityTypeConfiguration<EmloyeeEntity>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<EmloyeeEntity> builder)
    {
        builder.ToTable("employees");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.UserId).IsRequired();
        builder.HasIndex(e => e.UserId).IsUnique();
        builder.HasOne<UserEntity>()
            .WithOne()
            .HasForeignKey<EmloyeeEntity>(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.Position)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(e => e.Salary)
            .HasColumnType("decimal(18,2)");
    }
}
