using Infrastructure.Entities.Car;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Car;

public class ModelAutoConfiguration : IEntityTypeConfiguration<ModelAutoEntity>
{
    public void Configure(EntityTypeBuilder<ModelAutoEntity> builder)
    {
        builder.ToTable("models_auto");

        builder.HasKey(m => m.Id);

        // Привязка внешнего ключа ManufacturerId к ManufacturerEntity.Id
        builder.HasOne<ManufacturerEntity>()          // У одной модели один производитель
            .WithMany()             // У одного производителя много моделей (можно оставить .WithMany() пустым, если коллекции нет)
            .HasForeignKey(m => m.ManufacturerId)    // Поле внешнего ключа в таблице моделей
            .HasPrincipalKey(man => man.Id)          // Поле в таблице производителей (по умолчанию Id, можно опустить)
            .IsRequired()                            // Связь обязательна (NOT NULL)
            .OnDelete(DeleteBehavior.Restrict);      // Запрет на удаление производителя, если у него есть модели
    }
}
