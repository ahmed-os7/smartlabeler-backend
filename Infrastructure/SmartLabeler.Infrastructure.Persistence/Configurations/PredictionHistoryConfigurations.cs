using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartLabeler.Core.Domain.Entities;

namespace SmartLabeler.Infrastructure.Persistence.Configurations;

public class PredictionHistoryConfigurations : IEntityTypeConfiguration<PredictionHistory>
{
    public void Configure(EntityTypeBuilder<PredictionHistory> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.PredictedLabel)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasOne(x => x.Image)
            .WithMany(x => x.Predictions)
            .HasForeignKey(x => x.ImageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
