using SmartLabeler.Core.Domain.Entities;
using SmartLabeler.Core.Domain.Interfaces;
using SmartLabeler.Infrastructure.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace SmartLabeler.Infrastructure.Persistence.Repositories;

public class ImageRepository : GenericRepository<Image>, IImageRepository
{
    public ImageRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<(IEnumerable<Image> Data, int TotalCount)> GetPagedImagesAsync(int pageNumber, int pageSize, string? searchTerm = null, bool? isLabeled = null)
    {
        var query = _context.Images.AsQueryable();

        if (!string.IsNullOrEmpty(searchTerm))
        {
            query = query.Where(x => x.OriginalFileName.Contains(searchTerm));
        }

        if (isLabeled.HasValue)
        {
            query = query.Where(x => x.IsLabeled == isLabeled.Value);
        }

        var totalCount = await query.CountAsync();
        var data = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (data, totalCount);
    }
}
