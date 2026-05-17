using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartLabeler.Core.Domain.Entities;

namespace SmartLabeler.Infrastructure.Persistence.Configurations;

public class ModelInfoConfigurations : IEntityTypeConfiguration<ModelInfo>
{
    public void Configure(EntityTypeBuilder<ModelInfo> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ModelName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.Version)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
