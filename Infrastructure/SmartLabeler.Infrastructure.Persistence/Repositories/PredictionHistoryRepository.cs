using Microsoft.EntityFrameworkCore;
using SmartLabeler.Core.Domain.Entities;
using SmartLabeler.Core.Domain.Interfaces;
using SmartLabeler.Infrastructure.Persistence.DbContexts;

namespace SmartLabeler.Infrastructure.Persistence.Repositories;

public class PredictionHistoryRepository : GenericRepository<PredictionHistory>, IPredictionHistoryRepository
{
    public PredictionHistoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<PredictionHistory>> GetByImageIdAsync(int imageId)
    {
        return await _context.PredictionHistories
            .Where(p => p.ImageId == imageId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<PredictionHistory?> GetLatestByImageIdAsync(int imageId)
    {
        return await _context.PredictionHistories
            .Where(p => p.ImageId == imageId)
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefaultAsync();
    }
}
