using SmartLabeler.Core.Domain.Common;

namespace SmartLabeler.Core.Domain.Entities;

public class PredictionHistory : BaseEntity
{
    public int ImageId { get; set; }
    public Image? Image { get; set; }
    
    public string PredictedLabel { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public double Entropy { get; set; }
    public bool IsUncertain { get; set; }
    
    // Keeping these for internal tracking if needed, though not strictly in the user's list
    public double UncertaintyScore { get; set; }
    public string ModelVersion { get; set; } = string.Empty;
    public double ProcessingTime { get; set; }
    public string AiSource { get; set; } = string.Empty;
}
