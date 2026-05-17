using Microsoft.EntityFrameworkCore;
using SmartLabeler.Core.Domain.Entities;
using SmartLabeler.Core.Domain.Interfaces;
using SmartLabeler.Infrastructure.Persistence.DbContexts;

namespace SmartLabeler.Infrastructure.Persistence.Repositories;

public class SettingsRepository : GenericRepository<Settings>, ISettingsRepository
{
    public SettingsRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Settings?> GetByKeyAsync(string key)
    {
        return await _context.Settings.FirstOrDefaultAsync(x => x.Key == key);
    }

    public async Task<IEnumerable<Settings>> GetByCategoryAsync(string category)
    {
        return await _context.Settings.Where(x => x.Category == category).ToListAsync();
    }
}
