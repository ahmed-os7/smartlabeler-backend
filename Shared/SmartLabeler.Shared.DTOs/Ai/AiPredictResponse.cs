namespace SmartLabeler.Shared.DTOs.Ai;

/// <summary>
/// Response body returned by POST /api/Model/predict/{imageId}.
/// Shape verified against the live HF Space endpoint.
/// </summary>
public sealed class AiPredictResponse
{
    public string ImageId { get; set; } = string.Empty;
    public int PredictedLabelIndex { get; set; }
    public double Confidence { get; set; }
}
