using SmartLabeler.Core.Domain.Entities;
using SmartLabeler.Core.Domain.Interfaces;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Shared.DTOs.Labels;
using SmartLabeler.Shared.DTOs.Images;
using SmartLabeler.Shared.Responses.ApiResponses;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Http;
// ... (I will preserve other usings) ...

namespace SmartLabeler.Core.Service.Implementations;

public class LabelingService : ILabelingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILabelRepository _labelRepository;
    private readonly IImageRepository _imageRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public LabelingService(IUnitOfWork unitOfWork, ILabelRepository labelRepository, IImageRepository imageRepository, IHttpContextAccessor httpContextAccessor)
    {
        _unitOfWork = unitOfWork;
        _labelRepository = labelRepository;
        _imageRepository = imageRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ApiResponse<NextImageResponseDto>> GetNextImageForLabelingAsync()
    {
        var nextImage = (await _imageRepository.FindAsync(x => !x.IsLabeled && !x.IsDeleted))
            .OrderByDescending(x => x.Priority)
            .ThenBy(x => x.CreatedAt)
            .FirstOrDefault();

        if (nextImage == null) return ApiResponse<NextImageResponseDto>.Fail("No more images to label.");

        var request = _httpContextAccessor.HttpContext?.Request;
        var baseUrl = request != null ? $"{request.Scheme}://{request.Host}" : string.Empty;

        var prediction = (await _unitOfWork.Repository<PredictionHistory>().FindAsync(x => x.ImageId == nextImage.Id))
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefault();

        return ApiResponse<NextImageResponseDto>.Success(new NextImageResponseDto
        {
            ImageId = nextImage.Id,
            ImageUrl = $"{baseUrl}{nextImage.Path}",
            PredictedLabel = prediction?.PredictedLabel ?? string.Empty,
            Confidence = prediction?.Confidence ?? 0,
            Entropy = prediction?.Entropy ?? 0,
            IsUncertain = prediction?.IsUncertain ?? false
        }, "Next image retrieved successfully.");
    }

    public async Task<ApiResponse<bool>> SubmitLabelAsync(SubmitLabelDto submitDto, string userId)
    {
        var image = await _imageRepository.GetByIdAsync(submitDto.ImageId);
        if (image == null) return ApiResponse<bool>.Fail("Image not found.");
        if (image.IsLabeled) return ApiResponse<bool>.Fail("Image is already labeled.");

        var label = new Label
        {
            Annotation = submitDto.Annotation,
            Metadata = submitDto.Metadata,
            ImageId = submitDto.ImageId,
            UserId = userId
        };

        await _labelRepository.AddAsync(label);
        
        image.IsLabeled = true;
        _imageRepository.Update(image);

        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Success(true, "Label submitted successfully.");
    }

    public async Task<ApiResponse<bool>> UpdateLabelAsync(int imageId, SubmitLabelDto updateDto, string userId)
    {
        var label = (await _labelRepository.FindAsync(x => x.ImageId == imageId && x.UserId == userId))
            .FirstOrDefault();

        if (label == null) return ApiResponse<bool>.Fail("Label not found for this user and image.");

        label.Annotation = updateDto.Annotation;
        label.Metadata = updateDto.Metadata;
        
        _labelRepository.Update(label);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Success(true, "Label updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteLabelAsync(int imageId, string userId)
    {
        var label = (await _labelRepository.FindAsync(x => x.ImageId == imageId && x.UserId == userId))
            .FirstOrDefault();

        if (label == null) return ApiResponse<bool>.Fail("Label not found.");

        _labelRepository.Remove(label);

        // Check if there are other labels for this image (if the system allows multi-labeling)
        // For now, we assume 1 label per image for simplicity and set IsLabeled to false.
        var image = await _imageRepository.GetByIdAsync(imageId);
        if (image != null)
        {
            image.IsLabeled = false;
            _imageRepository.Update(image);
        }

        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Success(true, "Label deleted successfully.");
    }

    public async Task<ApiResponse<IEnumerable<LabelHistoryDto>>> GetLabelingHistoryAsync(string userId)
    {
        var history = await _labelRepository.GetUserLabelingHistoryAsync(userId);
        
        var historyDtos = history.Select(x => new LabelHistoryDto
        {
            LabelId = x.Id,
            ImageId = x.ImageId,
            ImageName = x.Image?.OriginalFileName ?? "Unknown",
            ImagePath = x.Image?.Path ?? string.Empty,
            Annotation = x.Annotation,
            LabeledAt = x.CreatedAt
        });

        return ApiResponse<IEnumerable<LabelHistoryDto>>.Success(historyDtos, "Label history retrieved successfully.");
    }

public async Task<byte[]> ExportLabelsCsvAsync()
{
    var labels = await _labelRepository.GetAllAsync();

    var rows = labels
        .Where(x => !x.IsDeleted)
        .OrderByDescending(x => x.CreatedAt)
        .Select(x => new
        {
            LabelId = x.Id,
            ImageId = x.ImageId,
            ImageName = x.Image != null ? x.Image.OriginalFileName : "",
            Annotation = x.Annotation,
            Metadata = x.Metadata,
            UserId = x.UserId,
            CreatedAt = x.CreatedAt
        })
        .ToList();

    var csv = new StringBuilder();

    csv.AppendLine("LabelId,ImageId,ImageName,Annotation,Metadata,UserId,CreatedAt");

    foreach (var row in rows)
    {
        csv.AppendLine(
            $"{row.LabelId}," +
            $"{row.ImageId}," +
            $"\"{EscapeCsv(row.ImageName)}\"," +
            $"\"{EscapeCsv(row.Annotation)}\"," +
            $"\"{EscapeCsv(row.Metadata)}\"," +
            $"\"{EscapeCsv(row.UserId)}\"," +
            $"\"{row.CreatedAt:yyyy-MM-dd HH:mm:ss}\""
        );
    }

    return Encoding.UTF8.GetBytes(csv.ToString());
}

private static string EscapeCsv(string? value)
{
    if (string.IsNullOrWhiteSpace(value))
        return string.Empty;

    return value.Replace("\"", "\"\"");
}
}
