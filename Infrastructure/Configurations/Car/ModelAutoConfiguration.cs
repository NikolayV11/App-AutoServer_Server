using Infrastructure.Entities.Car;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Car;

public class ModelAutoConfiguration : IEntityTypeConfiguration<ModelAutoEntity>
{
    public void Configure(EntityTypeBuilder<ModelAutoEntity> builder)
    {
        builder.ToTable("models_auto", t =>
        {
            // 1. Защита длины строки (минимум 3 символа без учёта пробелов по краям)
            t.HasCheckConstraint("CK_ModelAuto_Model_MinLength", "length(trim(\"Model\")) >= 3");

            // 2. Дополнительно: защита логики дат (дата окончания не раньше даты начала)
            t.HasCheckConstraint("CK_ModelAuto_Dates_Order", "\"EndDate\" IS NULL OR \"EndDate\" >= \"StartDate\"");
        });

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Model)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(
            m => new
            {
                m.ManufacturerId, m.Model, m.Generation
            }).
            IsUnique();

        // Привязка внешнего ключа ManufacturerId к ManufacturerEntity.Id
        builder.HasOne<ManufacturerEntity>()          // У одной модели один производитель
            .WithMany()             // У одного производителя много моделей (можно оставить .WithMany() пустым, если коллекции нет)
            .HasForeignKey(m => m.ManufacturerId)    // Поле внешнего ключа в таблице моделей
            .HasPrincipalKey(man => man.Id)          // Поле в таблице производителей (по умолчанию Id, можно опустить)
            .IsRequired()                            // Связь обязательна (NOT NULL)
            .OnDelete(DeleteBehavior.Restrict);      // Запрет на удаление производителя, если у него есть модели

        builder.HasOne<GenerationEntity>()
            .WithMany()
            .HasForeignKey(m => m.Generation)
            .HasPrincipalKey(g => g.Id)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
