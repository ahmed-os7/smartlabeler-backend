using System.Text.Json.Serialization;

namespace SmartLabeler.Shared.DTOs.Ai;

/// <summary>
/// Response from GET /api/Model/metrics. Example: { "accuracy": 0.85, "labeled_count": 100 }.
/// </summary>
public sealed class AiMetricsResponse
{
    public double Accuracy { get; set; }

    [JsonPropertyName("labeled_count")]
    public int LabeledCount { get; set; }
}
