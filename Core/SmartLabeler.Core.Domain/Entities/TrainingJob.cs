using SmartLabeler.Core.Domain.Common;

namespace SmartLabeler.Core.Domain.Entities;

public class TrainingJob : BaseEntity
{
    public string ExternalJobId { get; set; } = string.Empty;
    public string Status { get; set; } = "Queued"; // Queued, Running, Completed, Failed, Stopped
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public string? ErrorMessage { get; set; }
    public string ModelType { get; set; } = "ImageClassification";
}
