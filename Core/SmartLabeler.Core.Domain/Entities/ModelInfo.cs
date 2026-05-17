using SmartLabeler.Core.Domain.Common;

namespace SmartLabeler.Core.Domain.Entities;

public class ModelInfo : BaseEntity
{
    public string ModelName { get; set; } = string.Empty;
    public string Version { get; set; } = "1.0.0";
    public double Accuracy { get; set; }
    public double Precision { get; set; }
    public double Recall { get; set; }
    public double F1Score { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastTrainedAt { get; set; }
}
