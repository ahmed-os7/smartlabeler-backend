using Microsoft.AspNetCore.Hosting;
using SmartLabeler.Core.Domain.Entities;
using SmartLabeler.Core.Domain.Interfaces;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Shared.DTOs.Images;
using SmartLabeler.Shared.Responses.ApiResponses;
using SmartLabeler.Shared.Responses.PaginationResponses;
using SmartLabeler.Shared.Helpers.PaginationHelper;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace SmartLabeler.Core.Service.Implementations;

public class ImageService : IImageService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IImageRepository _imageRepository;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private const string UploadsFolder = "uploads/images";

    public ImageService(IUnitOfWork unitOfWork, IImageRepository imageRepository, IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _imageRepository = imageRepository;
        _env = env;
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ApiResponse<ImageUploadResponseDto>> UploadImagesAsync(UploadImageDto uploadDto, string userId)
    {
        var response = new ImageUploadResponseDto();
        var uploadPath = Path.Combine(_env.ContentRootPath, "wwwroot", UploadsFolder);
        
        long maxUploadSize = _configuration.GetValue<long>("UploadSettings:MaxUploadSize", 5 * 1024 * 1024);
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var allowedMimeTypes = new[] { "image/jpeg", "image/png" };

        if (!Directory.Exists(uploadPath))
            Directory.CreateDirectory(uploadPath);

        foreach (var file in uploadDto.Files)
        {
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(extension) || !allowedMimeTypes.Contains(file.ContentType.ToLower()) || file.Length > maxUploadSize)
            {
                response.FailedCount++;
                continue;
            }

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var image = new Image
            {
                Name = fileName,
                OriginalFileName = file.FileName,
                Path = $"/{UploadsFolder}/{fileName}",
                Size = file.Length,
                Extension = extension,
                UserId = userId,
                IsLabeled = false
            };

            await _imageRepository.AddAsync(image);
            await _unitOfWork.SaveChangesAsync();

            response.UploadedImages.Add(MapToDto(image));
            response.UploadedCount++;
        }

        return ApiResponse<ImageUploadResponseDto>.Success(response, "Images processed.");
    }

    public async Task<PagedResponse<IEnumerable<ImageResponseDto>>> GetImagesAsync(ImageQueryDto queryDto)
    {
        var (data, totalRecords) = await _imageRepository.GetPagedImagesAsync(
            queryDto.PageNumber, 
            queryDto.PageSize, 
            queryDto.SearchTerm, 
            queryDto.IsLabeled);

        var pagedDataDto = data.Select(MapToDto);

        return PaginationHelper.CreatePagedResponse(pagedDataDto, queryDto.PageNumber, queryDto.PageSize, totalRecords);
    }

    public async Task<ApiResponse<ImageResponseDto>> GetImageByIdAsync(int id)
    {
        var image = await _imageRepository.GetByIdAsync(id);
        if (image == null) return ApiResponse<ImageResponseDto>.Fail("Image not found");

        return ApiResponse<ImageResponseDto>.Success(MapToDto(image), "Image retrieved successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteImageAsync(int id)
    {
        var image = await _imageRepository.GetByIdAsync(id);
        if (image == null) return ApiResponse<bool>.Fail("Image not found");

        image.IsDeleted = true;
        _imageRepository.Update(image);
        await _unitOfWork.SaveChangesAsync();

        // Optionally delete physical file
        // var filePath = Path.Combine(_env.ContentRootPath, "wwwroot", image.Path.TrimStart('/'));
        // if (File.Exists(filePath)) File.Delete(filePath);

        return ApiResponse<bool>.Success(true, "Image deleted successfully");
    }

    public async Task<PagedResponse<IEnumerable<ImageResponseDto>>> GetLabeledImagesAsync(int pageNumber, int pageSize)
    {
        return await GetImagesAsync(new ImageQueryDto { PageNumber = pageNumber, PageSize = pageSize, IsLabeled = true });
    }

    public async Task<PagedResponse<IEnumerable<ImageResponseDto>>> GetUnlabeledImagesAsync(int pageNumber, int pageSize)
    {
        return await GetImagesAsync(new ImageQueryDto { PageNumber = pageNumber, PageSize = pageSize, IsLabeled = false });
    }

    public async Task<ApiResponse<int>> GetTotalCountAsync()
    {
        var count = await _imageRepository.CountAsync();
        return ApiResponse<int>.Success(count, "Total images count retrieved.");
    }

    public async Task<ApiResponse<int>> GetLabeledCountAsync()
    {
        var count = await _imageRepository.CountAsync(x => x.IsLabeled);
        return ApiResponse<int>.Success(count, "Labeled images count retrieved.");
    }

    public async Task<ApiResponse<int>> GetUnlabeledCountAsync()
    {
        var count = await _imageRepository.CountAsync(x => !x.IsLabeled);
        return ApiResponse<int>.Success(count, "Unlabeled images count retrieved.");
    }

    private ImageResponseDto MapToDto(Image image)
    {
        var request = _httpContextAccessor.HttpContext?.Request;
        var baseUrl = request != null ? $"{request.Scheme}://{request.Host}" : string.Empty;

        return new ImageResponseDto
        {
            Id = image.Id,
            Name = image.Name,
            OriginalFileName = image.OriginalFileName,
            Path = $"{baseUrl}{image.Path}",
            Size = image.Size,
            Extension = image.Extension,
            IsLabeled = image.IsLabeled,
            CreatedAt = image.CreatedAt
        };
    }
}
