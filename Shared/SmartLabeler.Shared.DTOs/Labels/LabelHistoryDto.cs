namespace SmartLabeler.Shared.DTOs.Labels;

public class LabelHistoryDto
{
    public int LabelId { get; set; }
    public int ImageId { get; set; }
    public string ImageName { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
    public string Annotation { get; set; } = string.Empty;
    public DateTime LabeledAt { get; set; }
}
