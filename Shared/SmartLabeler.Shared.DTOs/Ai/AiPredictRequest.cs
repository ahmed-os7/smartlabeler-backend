using System.ComponentModel.DataAnnotations;

namespace SmartLabeler.Shared.DTOs.Ai;

/// <summary>
/// Request body for POST /api/Model/predict/{imageId}.
/// Mirrors the HF Space PredictRequest schema exactly.
/// </summary>
public sealed class AiPredictRequest
{
    [Required]
    [Url]
    public string ImageUrl { get; set; } = string.Empty;
}
