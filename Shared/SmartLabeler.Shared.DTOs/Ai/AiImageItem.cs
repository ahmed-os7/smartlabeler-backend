using System.ComponentModel.DataAnnotations;

namespace SmartLabeler.Shared.DTOs.Ai;

/// <summary>
/// One image inside <see cref="AiEntropyRequest"/>. Mirrors ImageItem.
/// </summary>
public sealed class AiImageItem
{
    [Required]
    public string ImageId { get; set; } = string.Empty;

    [Required]
    [Url]
    public string ImageUrl { get; set; } = string.Empty;
}
