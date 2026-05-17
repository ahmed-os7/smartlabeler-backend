using SmartLabeler.Shared.DTOs.Settings;
using SmartLabeler.Shared.Responses.ApiResponses;

namespace SmartLabeler.Core.Service.Abstraction.Interfaces;

public interface ISettingsService
{
    Task<ApiResponse<IEnumerable<SettingsDto>>> GetAllSettingsAsync();
    Task<ApiResponse<SettingsDto>> GetSettingByKeyAsync(string key);
    Task<ApiResponse<bool>> UpdateSettingAsync(SettingsDto settingsDto);
    Task<ApiResponse<IEnumerable<SettingsDto>>> GetSettingsByCategoryAsync(string category);
}
