using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Extensions;

public static class ModelBuilderExtensions
{
    public static void SeedEnumTable<TEnum, TEntity>(
        this ModelBuilder modelBuilder,
        string tableName,
        Func<TEnum, TEntity> convert)
        where TEnum : struct, Enum
        where TEntity : class
    {
        var entities = Enum.GetValues<TEnum>().Select(convert);

        modelBuilder.Entity<TEntity>(builder =>
        {
            builder.ToTable(tableName);
            builder.Property("Id").ValueGeneratedNever();
            builder.HasData(entities);
        });
    }
}
