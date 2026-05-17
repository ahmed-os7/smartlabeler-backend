using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartLabeler.Core.Domain.Entities;

namespace SmartLabeler.Infrastructure.Persistence.Configurations;

public class TrainingJobConfigurations : IEntityTypeConfiguration<TrainingJob>
{
    public void Configure(EntityTypeBuilder<TrainingJob> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ExternalJobId)
            .HasMaxLength(255);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
