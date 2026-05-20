using SmartLabeler.Shared.DTOs.Ai;
using SmartLabeler.Shared.DTOs.Models;
using SmartLabeler.Shared.Responses.ApiResponses;
using SmartLabeler.Core.Domain.Entities;
namespace SmartLabeler.Core.Service.Abstraction.Interfaces;

public interface IModelService
{
    Task<ApiResponse<AiPredictResponse>> PredictImageAsync(int imageId, AiPredictRequest request);

    Task<ApiResponse<AiRetrainResponse>> RetrainModelAsync(AiRetrainRequest request);

    Task<ApiResponse<AiEntropyResponse>> GetUncertainImagesAsync(AiEntropyRequest request);

    Task<ApiResponse<AiStatusResponse>> GetModelStatusAsync();

    Task<ApiResponse<AiMetricsResponse>> GetModelMetricsAsync();

    Task<ApiResponse<AiVersionResponse>> GetModelVersionAsync();

    Task<ApiResponse<IEnumerable<PredictionDto>>> GetPredictionsAsync();

    Task<ApiResponse<IEnumerable<UncertainPrediction>>> GetSavedUncertainPredictionsAsync();     

}
