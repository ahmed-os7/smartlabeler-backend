using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Shared.DTOs.Ai;

namespace SmartLabeler.Core.Service.Implementations;

/// <summary>
/// Typed HttpClient implementation of <see cref="IAiModelService"/>. Registered via
/// <c>AddHttpClient&lt;IAiModelService, AiModelService&gt;</c> so its lifetime and socket
/// pool are managed by <c>IHttpClientFactory</c>.
/// </summary>
public sealed class AiModelService : IAiModelService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AiModelService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public AiModelService(HttpClient httpClient, ILogger<AiModelService> logger)
    {
        _httpClient = httpClient;
        _logger     = logger;
    }

    public async Task<AiPredictResponse> PredictAsync(string imageId, AiPredictRequest request, CancellationToken cancellationToken = default)
    {
        var path = $"api/Model/predict/{Uri.EscapeDataString(imageId)}";
        _logger.LogInformation("AI POST {Path} (url={ImageUrl})", path, request.ImageUrl);

        return await PostAsync<AiPredictRequest, AiPredictResponse>(path, request, cancellationToken);
    }

    public Task<AiRetrainResponse> RetrainAsync(AiRetrainRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("AI POST api/Model/retrain (images={Count}, numClasses={N})",
            request.Images.Count, request.NumClasses);

        return PostAsync<AiRetrainRequest, AiRetrainResponse>("api/Model/retrain", request, cancellationToken);
    }

    public Task<AiEntropyResponse> GetUncertainImagesAsync(AiEntropyRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("AI POST api/Model/uncertain-images (images={Count})", request.Images.Count);

        return PostAsync<AiEntropyRequest, AiEntropyResponse>("api/Model/uncertain-images", request, cancellationToken);
    }

    public Task<AiStatusResponse> GetStatusAsync(CancellationToken cancellationToken = default)
        => GetAsync<AiStatusResponse>("api/Model/status", cancellationToken);

    public Task<AiMetricsResponse> GetMetricsAsync(CancellationToken cancellationToken = default)
        => GetAsync<AiMetricsResponse>("api/Model/metrics", cancellationToken);

    public Task<AiVersionResponse> GetVersionAsync(CancellationToken cancellationToken = default)
        => GetAsync<AiVersionResponse>("api/Model/version", cancellationToken);

    private async Task<TResponse> GetAsync<TResponse>(string path, CancellationToken cancellationToken)
        where TResponse : new()
    {
        try
        {
            using var response = await _httpClient.GetAsync(path, cancellationToken);
            return await DeserializeOrThrowAsync<TResponse>(path, response, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "AI call failed: GET {Path}", path);
            throw new InvalidOperationException($"AI service call failed: GET {path}. {ex.Message}", ex);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "AI call timed out: GET {Path}", path);
            throw new InvalidOperationException($"AI service call timed out: GET {path}.", ex);
        }
    }

    private async Task<TResponse> PostAsync<TRequest, TResponse>(string path, TRequest request, CancellationToken cancellationToken)
        where TResponse : new()
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync(path, request, JsonOptions, cancellationToken);
            return await DeserializeOrThrowAsync<TResponse>(path, response, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "AI call failed: POST {Path}", path);
            throw new InvalidOperationException($"AI service call failed: POST {path}. {ex.Message}", ex);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "AI call timed out: POST {Path}", path);
            throw new InvalidOperationException($"AI service call timed out: POST {path}.", ex);
        }
    }

    private async Task<TResponse> DeserializeOrThrowAsync<TResponse>(string path, HttpResponseMessage response, CancellationToken cancellationToken)
        where TResponse : new()
    {
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning("AI non-success: {Path} -> {Status}. Body: {Body}",
                path, (int)response.StatusCode, Truncate(errorBody, 500));

            throw new InvalidOperationException(
                $"AI service returned {(int)response.StatusCode} for {path}: {Truncate(errorBody, 200)}");
        }

        var payload = await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, cancellationToken);
        return payload ?? new TResponse();
    }

    private static string Truncate(string value, int max)
        => string.IsNullOrEmpty(value) || value.Length <= max ? value : value[..max] + "...";
}
