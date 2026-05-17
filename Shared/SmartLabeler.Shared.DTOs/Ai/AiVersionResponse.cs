namespace SmartLabeler.Shared.DTOs.Ai;

/// <summary>
/// Response from GET /api/Model/version. Example: { "version": "1.0", "model": "ResNet-18 Active Learning" }.
/// </summary>
public sealed class AiVersionResponse
{
    public string Version { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
}
