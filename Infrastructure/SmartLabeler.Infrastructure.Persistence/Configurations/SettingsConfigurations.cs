using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartLabeler.Core.Domain.Entities;

namespace SmartLabeler.Infrastructure.Persistence.Configurations;

public class SettingsConfigurations : IEntityTypeConfiguration<Settings>
{
    public void Configure(EntityTypeBuilder<Settings> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Key)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.Key).IsUnique();

        builder.Property(x => x.Value)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.Category)
            .HasMaxLength(50);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
