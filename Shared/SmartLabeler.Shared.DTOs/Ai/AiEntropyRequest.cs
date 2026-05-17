using System.ComponentModel.DataAnnotations;

namespace SmartLabeler.Shared.DTOs.Ai;

/// <summary>
/// Request body for POST /api/Model/uncertain-images. Mirrors EntropyRequest.
/// </summary>
public sealed class AiEntropyRequest
{
    [Required]
    [MinLength(1)]
    public List<AiImageItem> Images { get; set; } = new();
}
