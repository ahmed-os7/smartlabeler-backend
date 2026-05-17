namespace SmartLabeler.Shared.DTOs.Models;

/// <summary>
/// Strongly-typed options for the AI integration service.
/// Bound from the "AIModelSettings" section in appsettings.json.
/// </summary>
public class AiModelSettings
{
    public const string SectionName = "AIModelSettings";

    /// <summary>
    /// Base URL of the AI / ML service.
    /// </summary>
    public string BaseUrl { get; set; } = "http://localhost:8000";

    /// <summary>
    /// HTTP request timeout (in seconds) for outbound calls to the AI service.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 60;

    /// <summary>
    /// Predictions below this confidence are flagged as uncertain (active learning).
    /// </summary>
    public double ConfidenceThreshold { get; set; } = 0.70;

    /// <summary>
    /// Predictions above this entropy are flagged as uncertain (active learning).
    /// </summary>
    public double EntropyThreshold { get; set; } = 1.0;
}
