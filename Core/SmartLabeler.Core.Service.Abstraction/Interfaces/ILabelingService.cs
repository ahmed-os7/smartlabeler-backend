using SmartLabeler.Shared.DTOs.Labels;
using SmartLabeler.Shared.DTOs.Images;
using SmartLabeler.Shared.Responses.ApiResponses;

namespace SmartLabeler.Core.Service.Abstraction.Interfaces;

public interface ILabelingService
{
    Task<ApiResponse<NextImageResponseDto>> GetNextImageForLabelingAsync();
    Task<ApiResponse<bool>> SubmitLabelAsync(SubmitLabelDto submitDto, string userId);
    Task<ApiResponse<bool>> UpdateLabelAsync(int imageId, SubmitLabelDto updateDto, string userId);
    Task<ApiResponse<bool>> DeleteLabelAsync(int imageId, string userId);
    Task<ApiResponse<IEnumerable<LabelHistoryDto>>> GetLabelingHistoryAsync(string userId);

    Task<byte[]> ExportLabelsCsvAsync();
}
