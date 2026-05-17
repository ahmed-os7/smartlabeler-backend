namespace SmartLabeler.Shared.DTOs.Images;

public class ImageQueryDto
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public bool? IsLabeled { get; set; }
}
