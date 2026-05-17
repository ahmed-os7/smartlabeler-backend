using SmartLabeler.Core.Domain.Entities;
using SmartLabeler.Core.Domain.Interfaces;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Shared.DTOs.Settings;
using SmartLabeler.Shared.Responses.ApiResponses;

namespace SmartLabeler.Core.Service.Implementations;

public class SettingsService : ISettingsService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISettingsRepository _settingsRepository;

    public SettingsService(IUnitOfWork unitOfWork, ISettingsRepository settingsRepository)
    {
        _unitOfWork = unitOfWork;
        _settingsRepository = settingsRepository;
    }

    public async Task<ApiResponse<IEnumerable<SettingsDto>>> GetAllSettingsAsync()
    {
        var settings = await _settingsRepository.GetAllAsync();
        var dtos = settings.Select(MapToDto);
        return ApiResponse<IEnumerable<SettingsDto>>.Success(dtos, "Settings retrieved successfully.");
    }

    public async Task<ApiResponse<SettingsDto>> GetSettingByKeyAsync(string key)
    {
        var setting = await _settingsRepository.GetByKeyAsync(key);
        if (setting == null) return ApiResponse<SettingsDto>.Fail("Setting not found");
        return ApiResponse<SettingsDto>.Success(MapToDto(setting), "Setting retrieved successfully.");
    }

    public async Task<ApiResponse<bool>> UpdateSettingAsync(SettingsDto settingsDto)
    {
        var setting = await _settingsRepository.GetByKeyAsync(settingsDto.Key);
        if (setting == null)
        {
            setting = new Settings
            {
                Key = settingsDto.Key,
                Value = settingsDto.Value,
                Description = settingsDto.Description,
                Category = settingsDto.Category
            };
            await _settingsRepository.AddAsync(setting);
        }
        else
        {
            setting.Value = settingsDto.Value;
            setting.Description = settingsDto.Description;
            setting.Category = settingsDto.Category;
            _settingsRepository.Update(setting);
        }

        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<bool>.Success(true, "Setting updated successfully");
    }

    public async Task<ApiResponse<IEnumerable<SettingsDto>>> GetSettingsByCategoryAsync(string category)
    {
        var settings = await _settingsRepository.GetByCategoryAsync(category);
        var dtos = settings.Select(MapToDto);
        return ApiResponse<IEnumerable<SettingsDto>>.Success(dtos, "Settings retrieved by group successfully.");
    }

    private static SettingsDto MapToDto(Settings settings)
    {
        return new SettingsDto
        {
            Key = settings.Key,
            Value = settings.Value,
            Description = settings.Description,
            Category = settings.Category
        };
    }
}
