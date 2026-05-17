using SmartLabeler.Core.Domain.Entities;
using SmartLabeler.Core.Domain.Interfaces;
using SmartLabeler.Infrastructure.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace SmartLabeler.Infrastructure.Persistence.Repositories;

public class LabelRepository : GenericRepository<Label>, ILabelRepository
{
    public LabelRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Label>> GetUserLabelingHistoryAsync(string userId)
    {
        return await _context.Set<Label>()
            .Include(x => x.Image)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }
}
