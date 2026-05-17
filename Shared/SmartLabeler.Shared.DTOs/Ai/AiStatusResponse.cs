namespace SmartLabeler.Shared.DTOs.Ai;

/// <summary>
/// Response from GET /api/Model/status. Example: { "status": "online", "device": "cpu" }.
/// </summary>
public sealed class AiStatusResponse
{
    public string Status { get; set; } = string.Empty;
    public string Device { get; set; } = string.Empty;
}
