using SmartLabeler.Core.Domain.Entities;

namespace SmartLabeler.Core.Domain.Interfaces;

public interface ISettingsRepository : IGenericRepository<Settings>
{
    Task<Settings?> GetByKeyAsync(string key);
    Task<IEnumerable<Settings>> GetByCategoryAsync(string category);
}
