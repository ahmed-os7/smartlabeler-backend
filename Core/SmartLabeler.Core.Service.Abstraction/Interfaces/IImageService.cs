using SmartLabeler.Shared.DTOs.Images;
using SmartLabeler.Shared.Responses.ApiResponses;
using SmartLabeler.Shared.Responses.PaginationResponses;

namespace SmartLabeler.Core.Service.Abstraction.Interfaces;

public interface IImageService
{
    Task<ApiResponse<ImageUploadResponseDto>> UploadImagesAsync(UploadImageDto uploadDto, string userId);
    Task<PagedResponse<IEnumerable<ImageResponseDto>>> GetImagesAsync(ImageQueryDto queryDto);
    Task<ApiResponse<ImageResponseDto>> GetImageByIdAsync(int id);
    Task<ApiResponse<bool>> DeleteImageAsync(int id);
    Task<PagedResponse<IEnumerable<ImageResponseDto>>> GetLabeledImagesAsync(int pageNumber, int pageSize);
    Task<PagedResponse<IEnumerable<ImageResponseDto>>> GetUnlabeledImagesAsync(int pageNumber, int pageSize);
    Task<ApiResponse<int>> GetTotalCountAsync();
    Task<ApiResponse<int>> GetLabeledCountAsync();
    Task<ApiResponse<int>> GetUnlabeledCountAsync();
}
