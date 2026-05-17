namespace SmartLabeler.Shared.DTOs.Images;

public class ImageResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public long Size { get; set; }
    public string Extension { get; set; } = string.Empty;
    public bool IsLabeled { get; set; }
    public double Priority { get; set; }
    public DateTime CreatedAt { get; set; }
}
