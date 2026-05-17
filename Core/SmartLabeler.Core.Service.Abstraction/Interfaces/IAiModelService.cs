using SmartLabeler.Shared.DTOs.Ai;

namespace SmartLabeler.Core.Service.Abstraction.Interfaces;

/// <summary>
/// Typed HTTP contract for the external SmartLabeler ML service hosted on HF Spaces.
/// Every method maps 1:1 to an endpoint and uses request/response DTOs that mirror
/// that endpoint's schema exactly.
/// </summary>
public interface IAiModelService
{
    /// <summary>POST /api/Model/predict/{imageId}</summary>
    Task<AiPredictResponse> PredictAsync(string imageId, AiPredictRequest request, CancellationToken cancellationToken = default);

    /// <summary>POST /api/Model/retrain</summary>
    Task<AiRetrainResponse> RetrainAsync(AiRetrainRequest request, CancellationToken cancellationToken = default);

    /// <summary>POST /api/Model/uncertain-images</summary>
    Task<AiEntropyResponse> GetUncertainImagesAsync(AiEntropyRequest request, CancellationToken cancellationToken = default);

    /// <summary>GET /api/Model/status</summary>
    Task<AiStatusResponse> GetStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>GET /api/Model/metrics</summary>
    Task<AiMetricsResponse> GetMetricsAsync(CancellationToken cancellationToken = default);

    /// <summary>GET /api/Model/version</summary>
    Task<AiVersionResponse> GetVersionAsync(CancellationToken cancellationToken = default);
}
