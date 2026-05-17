using SmartLabeler.Core.Domain.Entities;

namespace SmartLabeler.Core.Domain.Interfaces;

public interface IImageRepository : IGenericRepository<Image>
{
    Task<(IEnumerable<Image> Data, int TotalCount)> GetPagedImagesAsync(int pageNumber, int pageSize, string? searchTerm = null, bool? isLabeled = null);
}
