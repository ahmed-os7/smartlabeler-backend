using SmartLabeler.Shared.Responses.ApiResponses;

namespace SmartLabeler.Core.Service.Abstraction.Interfaces;

public interface ISystemService
{
    Task<ApiResponse<object>> GetHealthStatusAsync();
    Task<ApiResponse<IEnumerable<string>>> GetSystemLogsAsync(int count);
    Task<ApiResponse<bool>> ClearSystemCacheAsync();
}
