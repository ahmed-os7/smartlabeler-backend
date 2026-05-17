using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SmartLabeler.Shared.DTOs.Ai;

/// <summary>
/// Request body for POST /api/Model/retrain. Mirrors RetrainRequest.
/// </summary>
public sealed class AiRetrainRequest
{
    [Required]
    [MinLength(1)]
    public List<AiLabelItem> Images { get; set; } = new();

    [JsonPropertyName("num_classes")]
    [Range(1, 1000)]
    public int NumClasses { get; set; } = 10;
}
