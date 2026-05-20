using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartLabeler.Core.Domain.Entities;
using SmartLabeler.Core.Domain.Interfaces;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Shared.DTOs.Ai;
using SmartLabeler.Shared.DTOs.Models;
using SmartLabeler.Shared.Responses.ApiResponses;

namespace SmartLabeler.Core.Service.Implementations;

/// <summary>
/// Business orchestration for AI model operations. Delegates every external
/// call to <see cref="IAiModelService"/>; this class is responsible for
/// validating local state, persisting prediction history, and shaping
/// the <see cref="ApiResponse{T}"/> wrapper for the HTTP layer.
/// </summary>
public class ModelService : IModelService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAiModelService _aiModelService;
    private readonly IPredictionHistoryRepository _predictionRepository;
    private readonly IImageRepository _imageRepository;
    private readonly AiModelSettings _aiSettings;
    private readonly ILogger<ModelService> _logger;

    public ModelService(
        IUnitOfWork unitOfWork,
        IAiModelService aiModelService,
        IPredictionHistoryRepository predictionRepository,
        IImageRepository imageRepository,
        IOptions<AiModelSettings> aiSettings,
        ILogger<ModelService> logger)
    {
        _unitOfWork           = unitOfWork;
        _aiModelService       = aiModelService;
        _predictionRepository = predictionRepository;
        _imageRepository      = imageRepository;
        _aiSettings           = aiSettings.Value;
        _logger               = logger;
    }

    public async Task<ApiResponse<AiPredictResponse>> PredictImageAsync(int imageId, AiPredictRequest request)
    {
        try
        {
            var image = await _imageRepository.GetByIdAsync(imageId);
            if (image == null)
                return ApiResponse<AiPredictResponse>.Fail($"Image {imageId} not found.");

            var aiResponse = await _aiModelService.PredictAsync(imageId.ToString(), request);

            var isUncertain = aiResponse.Confidence < _aiSettings.ConfidenceThreshold;
            var uncertaintyScore = Math.Round(1.0 - aiResponse.Confidence, 4);

            image.Priority = uncertaintyScore;
            _imageRepository.Update(image);

            var record = new PredictionHistory
            {
                ImageId          = imageId,
                PredictedLabel   = aiResponse.PredictedLabelIndex.ToString(),
                Confidence       = aiResponse.Confidence,
                Entropy          = 0,
                IsUncertain      = isUncertain,
                UncertaintyScore = uncertaintyScore,
                ModelVersion     = string.Empty,
                AiSource         = "hf-space"
            };
            await _predictionRepository.AddAsync(record);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<AiPredictResponse>.Success(aiResponse, "Prediction completed successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Predict failed for imageId={ImageId}", imageId);
            return ApiResponse<AiPredictResponse>.Fail($"Prediction failed: {ex.Message}");
        }
    }

    public async Task<ApiResponse<AiRetrainResponse>> RetrainModelAsync(AiRetrainRequest request)
    {
        try
        {
            var aiResponse = await _aiModelService.RetrainAsync(request);

            var job = new TrainingJob
            {
                ExternalJobId = aiResponse.Status,
                Status        = string.Equals(aiResponse.Status, "success", StringComparison.OrdinalIgnoreCase)
                                    ? "Completed"
                                    : "Failed",
                StartedAt     = DateTime.UtcNow,
                FinishedAt    = DateTime.UtcNow,
                ModelType     = "Retraining",
                ErrorMessage  = string.Equals(aiResponse.Status, "success", StringComparison.OrdinalIgnoreCase)
                                    ? null
                                    : aiResponse.Message
            };

            await _unitOfWork.Repository<TrainingJob>().AddAsync(job);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<AiRetrainResponse>.Success(aiResponse, aiResponse.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Retrain failed (images={Count})", request.Images.Count);
            return ApiResponse<AiRetrainResponse>.Fail($"Failed to retrain: {ex.Message}");
        }
    }

    public async Task<ApiResponse<AiEntropyResponse>> GetUncertainImagesAsync(AiEntropyRequest request)
{
    try
    {
        var aiResponse = await _aiModelService.GetUncertainImagesAsync(request);

        var batchKey = DateTime.UtcNow.ToString("yyyyMMddHHmmss");

        foreach (var selected in aiResponse.SelectedImages)
        {
            if (!int.TryParse(selected.ImageId, out var imageId))
                continue;

            var exists = (await _unitOfWork.Repository<UncertainPrediction>().GetAllAsync())
                .Any(x => x.ImageId == imageId && !x.IsResolved);

            if (exists)
                continue;

            var uncertainRecord = new UncertainPrediction
            {
                ImageId = imageId,
                BatchKey = batchKey,
                PredictedLabel = string.Empty,
                Confidence = 0,
                EntropyScore = selected.EntropyScore,
                UncertaintyScore = selected.EntropyScore,
                ModelVersion = string.Empty,
                IsResolved = false
            };

            await _unitOfWork.Repository<UncertainPrediction>().AddAsync(uncertainRecord);
        }

        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<AiEntropyResponse>.Success(
            aiResponse,
            $"Returned and saved {aiResponse.SelectedImages.Count} uncertain image(s)."
        );
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Uncertain-images failed (images={Count})", request.Images.Count);
        return ApiResponse<AiEntropyResponse>.Fail($"Failed to retrieve uncertain images: {ex.Message}");
    }
}

    public async Task<ApiResponse<AiStatusResponse>> GetModelStatusAsync()
    {
        try
        {
            var aiResponse = await _aiModelService.GetStatusAsync();
            return ApiResponse<AiStatusResponse>.Success(aiResponse, "Status retrieved successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetStatus failed");
            return ApiResponse<AiStatusResponse>.Fail($"Failed to retrieve status: {ex.Message}");
        }
    }

    public async Task<ApiResponse<AiMetricsResponse>> GetModelMetricsAsync()
    {
        try
        {
            var aiResponse = await _aiModelService.GetMetricsAsync();

            var modelInfo = (await _unitOfWork.Repository<ModelInfo>().GetAllAsync()).FirstOrDefault();
            if (modelInfo == null)
            {
                modelInfo = new ModelInfo { ModelName = "MainModel", Accuracy = aiResponse.Accuracy };
                await _unitOfWork.Repository<ModelInfo>().AddAsync(modelInfo);
            }
            else
            {
                modelInfo.Accuracy = aiResponse.Accuracy;
                _unitOfWork.Repository<ModelInfo>().Update(modelInfo);
            }
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<AiMetricsResponse>.Success(aiResponse, "Metrics retrieved successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetMetrics failed");
            return ApiResponse<AiMetricsResponse>.Fail($"Failed to retrieve metrics: {ex.Message}");
        }
    }

    public async Task<ApiResponse<AiVersionResponse>> GetModelVersionAsync()
    {
        try
        {
            var aiResponse = await _aiModelService.GetVersionAsync();
            return ApiResponse<AiVersionResponse>.Success(aiResponse, "Version retrieved successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetVersion failed");
            return ApiResponse<AiVersionResponse>.Fail($"Failed to retrieve model version: {ex.Message}");
        }
    }

    public async Task<ApiResponse<IEnumerable<PredictionDto>>> GetPredictionsAsync()
    {
        try
        {
            var predictions = await _predictionRepository.GetAllAsync();
            var dtos = predictions.Select(p => new PredictionDto
            {
                ImageId          = p.ImageId,
                PredictedLabel   = p.PredictedLabel,
                ConfidenceScore  = p.Confidence,
                Entropy          = p.Entropy,
                UncertaintyScore = p.UncertaintyScore,
                ModelVersion     = p.ModelVersion
            });

            return ApiResponse<IEnumerable<PredictionDto>>.Success(dtos, "Predictions retrieved successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetPredictions failed");
            return ApiResponse<IEnumerable<PredictionDto>>.Fail($"Failed to retrieve predictions: {ex.Message}");
        }
    }

    public async Task<ApiResponse<IEnumerable<UncertainPrediction>>> GetSavedUncertainPredictionsAsync()
{
    try
    {
        var uncertainPredictions = await _unitOfWork
            .Repository<UncertainPrediction>()
            .GetAllAsync();

        var activeUncertain = uncertainPredictions
            .Where(x => !x.IsResolved)
            .OrderByDescending(x => x.CreatedAt)
            .ToList();

        return ApiResponse<IEnumerable<UncertainPrediction>>.Success(
            activeUncertain,
            "Saved uncertain predictions retrieved successfully."
        );
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Failed to retrieve saved uncertain predictions.");

        return ApiResponse<IEnumerable<UncertainPrediction>>.Fail(
            $"Failed to retrieve saved uncertain predictions: {ex.Message}"
        );
    }
}
}
