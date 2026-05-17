using Microsoft.AspNetCore.Http;

namespace SmartLabeler.Shared.DTOs.Images;

public class UploadImageDto
{
    public List<IFormFile> Files { get; set; } = new();
}
