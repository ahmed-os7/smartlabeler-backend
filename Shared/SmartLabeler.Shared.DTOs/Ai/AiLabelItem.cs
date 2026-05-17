using System.ComponentModel.DataAnnotations;

namespace SmartLabeler.Shared.DTOs.Ai;

/// <summary>
/// One labeled image inside <see cref="AiRetrainRequest"/>. Mirrors LabelItem.
/// </summary>
public sealed class AiLabelItem
{
    [Required]
    public string ImageId { get; set; } = string.Empty;

    [Required]
    [Url]
    public string ImageUrl { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int HumanLabel { get; set; }
}
