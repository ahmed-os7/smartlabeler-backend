namespace SmartLabeler.Shared.DTOs.Images;

public class ImageUploadResponseDto
{
    public int UploadedCount { get; set; }
    public int FailedCount { get; set; }
    public List<ImageResponseDto> UploadedImages { get; set; } = new();
}
