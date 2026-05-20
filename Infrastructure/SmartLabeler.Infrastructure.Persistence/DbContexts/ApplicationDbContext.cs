using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartLabeler.Core.Domain.Common;
using SmartLabeler.Core.Domain.Entities;

namespace SmartLabeler.Infrastructure.Persistence.DbContexts;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Image> Images { get; set; }
    public DbSet<Label> Labels { get; set; }
    public DbSet<ModelInfo> ModelInfos { get; set; }
    public DbSet<PredictionHistory> PredictionHistories { get; set; }

    public DbSet<UncertainPrediction> UncertainPredictions { get; set; }

    public DbSet<TrainingJob> TrainingJobs { get; set; }
    public DbSet<Settings> Settings { get; set; }
    public DbSet<PasswordResetOtp> PasswordResetOtps { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        builder.Entity<Image>().HasQueryFilter(x => !x.IsDeleted);
        builder.Entity<Label>().HasQueryFilter(x => !x.IsDeleted);
        builder.Entity<PredictionHistory>().HasQueryFilter(x => !x.IsDeleted);
        builder.Entity<UncertainPrediction>().HasQueryFilter(x => !x.IsDeleted);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = DateTime.UtcNow;
                    break;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
