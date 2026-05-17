using SmartLabeler.Core.Domain.Entities;

namespace SmartLabeler.Core.Domain.Interfaces;

public interface ILabelRepository : IGenericRepository<Label>
{
    Task<IEnumerable<Label>> GetUserLabelingHistoryAsync(string userId);
}
