using System.Text.Json.Serialization;

namespace SmartLabeler.Shared.DTOs.Ai;

/// <summary>
/// Response from POST /api/Model/uncertain-images.
/// </summary>
public sealed class AiEntropyResponse
{
    [JsonPropertyName("selected_images")]
    public List<AiSelectedImage> SelectedImages { get; set; } = new();
}
