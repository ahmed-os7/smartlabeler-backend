using SmartLabeler.Core.Domain.Common;

namespace SmartLabeler.Core.Domain.Entities;

public class Image : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public long Size { get; set; }
    public string Extension { get; set; } = string.Empty;
    public bool IsLabeled { get; set; } = false;
    public double Priority { get; set; } = 0.0; // Higher value means higher priority for labeling (Active Learning)
    
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
    
    public ICollection<PredictionHistory> Predictions { get; set; } = new List<PredictionHistory>();
}
