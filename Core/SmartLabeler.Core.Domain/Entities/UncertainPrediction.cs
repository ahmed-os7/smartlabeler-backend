using SmartLabeler.Core.Domain.Common;

namespace SmartLabeler.Core.Domain.Entities;

public class UncertainPrediction : BaseEntity
{
    public int ImageId { get; set; }
    public Image? Image { get; set; }

    public string BatchKey { get; set; } = string.Empty;

    public string PredictedLabel { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public double EntropyScore { get; set; }
    public double UncertaintyScore { get; set; }

    public string ModelVersion { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
}