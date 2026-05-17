using SmartLabeler.Core.Domain.Entities;

namespace SmartLabeler.Core.Domain.Interfaces;

public interface IPredictionHistoryRepository : IGenericRepository<PredictionHistory>
{
    Task<IEnumerable<PredictionHistory>> GetByImageIdAsync(int imageId);
    Task<PredictionHistory?> GetLatestByImageIdAsync(int imageId);
}
