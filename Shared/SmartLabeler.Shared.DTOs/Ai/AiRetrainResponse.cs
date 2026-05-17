namespace SmartLabeler.Shared.DTOs.Ai;

/// <summary>
/// Response from POST /api/Model/retrain. Example payload:
/// { "status": "success", "message": "Retrained on N images." }
/// </summary>
public sealed class AiRetrainResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
