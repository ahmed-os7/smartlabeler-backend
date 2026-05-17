using Microsoft.Extensions.Diagnostics.HealthChecks;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Shared.Responses.ApiResponses;
using Microsoft.Extensions.Caching.Memory;

namespace SmartLabeler.Core.Service.Implementations;

public class SystemService : ISystemService
{
    private readonly HealthCheckService _healthCheckService;
    private readonly IMemoryCache _cache;

    public SystemService(HealthCheckService healthCheckService, IMemoryCache cache)
    {
        _healthCheckService = healthCheckService;
        _cache = cache;
    }

    public async Task<ApiResponse<object>> GetHealthStatusAsync()
    {
        var report = await _healthCheckService.CheckHealthAsync();
        
        var result = new
        {
            Status = report.Status.ToString(),
            TotalDuration = report.TotalDuration,
            Entries = report.Entries.Select(e => new
            {
                e.Key,
                Status = e.Value.Status.ToString(),
                e.Value.Description,
                e.Value.Duration
            })
        };

        return ApiResponse<object>.Success(result, "System health retrieved successfully.");
    }

    public async Task<ApiResponse<IEnumerable<string>>> GetSystemLogsAsync(int count)
    {
        // Placeholder: In a real app, you would read from a log file or database
        var mockLogs = new List<string>
        {
            "Information: Application started at " + DateTime.UtcNow.AddHours(-1),
            "Warning: Slow response from AI service detected at " + DateTime.UtcNow.AddMinutes(-30),
            "Information: User 'admin' logged in at " + DateTime.UtcNow.AddMinutes(-10),
            "Error: Failed to process image #123 at " + DateTime.UtcNow.AddMinutes(-5)
        };

        return await Task.FromResult(ApiResponse<IEnumerable<string>>.Success(mockLogs.TakeLast(count), "Logs retrieved successfully."));
    }

    public async Task<ApiResponse<bool>> ClearSystemCacheAsync()
    {
        if (_cache is MemoryCache memoryCache)
        {
            memoryCache.Compact(1.0); // Simple way to clear memory cache
            return ApiResponse<bool>.Success(true, "System cache cleared successfully");
        }
        
        return ApiResponse<bool>.Fail("Could not clear cache: MemoryCache not available");
    }
}
