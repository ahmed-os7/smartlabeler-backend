namespace SmartLabeler.Shared.DTOs.Models;

/// <summary>
/// Data transfer object for AI prediction results
/// </summary>
public class PredictionDto
{
    /// <summary>
    /// ID of the associated image
    /// </summary>
    public int ImageId { get; set; }

    /// <summary>
    /// The label predicted by the AI model
    /// </summary>
    public string PredictedLabel { get; set; } = string.Empty;

    /// <summary>
    /// Probability score of the prediction (0.0 to 1.0)
    /// </summary>
    public double ConfidenceScore { get; set; }

    /// <summary>
    /// Calculated entropy of the prediction distribution
    /// </summary>
    public double Entropy { get; set; }

    /// <summary>
    /// Uncertainty score used for active learning selection
    /// </summary>
    public double UncertaintyScore { get; set; }

    /// <summary>
    /// Version of the model that generated this prediction
    /// </summary>
    public string ModelVersion { get; set; } = string.Empty;
}
