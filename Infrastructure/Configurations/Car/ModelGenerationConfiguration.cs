using Infrastructure.Entities.Car;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.Car;

public class ModelGenerationConfiguration : IEntityTypeConfiguration<ModelGenerationEntity>
{
    public void Configure(EntityTypeBuilder<ModelGenerationEntity> builder)
    {
        builder.ToTable("models_generations", t =>{

            // 2. Дополнительно: защита логики дат (дата окончания не раньше даты начала)
            t.HasCheckConstraint("CK_ModelAuto_Dates_Order", "\"EndDate\" IS NULL OR \"EndDate\" >= \"StartDate\"");
            }
        );

        builder.HasKey(m => m.Id);

        builder.HasOne<ModelAutoEntity>()
            .WithMany()
            .HasForeignKey(m => m.ModelAutoId)
            .HasPrincipalKey(m => m.Id)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<GenerationEntity>()
            .WithMany()
            .HasForeignKey(m => m.Generation)
            .HasPrincipalKey(g => g.Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
