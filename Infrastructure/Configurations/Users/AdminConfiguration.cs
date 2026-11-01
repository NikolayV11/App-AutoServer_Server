using Infrastructure.Entities.Profiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Users;

public class AdminConfiguration : IEntityTypeConfiguration<AdminEntity>
{
    public void Configure(EntityTypeBuilder<AdminEntity> builder)
    {
        builder.ToTable("admins");

        builder.HasKey(a => a.Id);

        // Настройка внешнего ключа и уникального индекса
        builder.Property(a => a.UserId)
            .IsRequired();

        builder.HasIndex(a => a.UserId)
            .IsUnique();

        builder.Property(a => a.Department)
            .IsRequired()
            .HasMaxLength(150);

        // Явная настройка типа для decimal, чтобы избежать предупреждений EF Core
        builder.Property(a => a.Salary)
            .HasColumnType("decimal(18,2)");

        // Опционально: Настройка Foreign Key связи с таблицей пользователей
        builder.HasOne<UserEntity>()
            .WithOne()
            .HasForeignKey<AdminEntity>(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
