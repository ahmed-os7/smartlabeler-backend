namespace SmartLabeler.Shared.DTOs.Ai;

/// <summary>
/// One entry inside <see cref="AiEntropyResponse.SelectedImages"/>.
/// </summary>
public sealed class AiSelectedImage
{
    public string ImageId { get; set; } = string.Empty;
    public double EntropyScore { get; set; }
}
