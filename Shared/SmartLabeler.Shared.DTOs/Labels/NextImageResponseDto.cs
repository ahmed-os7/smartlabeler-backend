namespace SmartLabeler.Shared.DTOs.Labels;

public class NextImageResponseDto
{
    public int ImageId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string PredictedLabel { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public double Entropy { get; set; }
    public bool IsUncertain { get; set; }
}
