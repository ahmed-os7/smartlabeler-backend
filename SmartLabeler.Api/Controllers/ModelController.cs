using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Shared.DTOs.Ai;

namespace SmartLabeler.Api.Controllers;

/// <summary>
/// AI Model integration. All request/response shapes mirror the upstream
/// SmartLabeler ML service contract exactly.
/// </summary>
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class ModelController : ControllerBase
{
    private readonly IModelService _modelService;

    public ModelController(IModelService modelService)
    {
        _modelService = modelService;
    }

    /// <summary>Predicts a label for an image using the upstream AI service.</summary>
    [HttpPost("predict/{imageId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Predict(int imageId, [FromBody] AiPredictRequest request)
    {
        var result = await _modelService.PredictImageAsync(imageId, request);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    /// <summary>Triggers an upstream retraining run using the provided labeled images.</summary>
    [HttpPost("retrain")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Retrain([FromBody] AiRetrainRequest request)
    {
        var result = await _modelService.RetrainModelAsync(request);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    /// <summary>Ranks the provided images by entropy and returns the most uncertain ones.</summary>
    [HttpPost("uncertain-images")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UncertainImages([FromBody] AiEntropyRequest request)
    {
        var result = await _modelService.GetUncertainImagesAsync(request);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    /// <summary>Returns the upstream AI service health/status.</summary>
    [HttpGet("status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatus()
    {
        var result = await _modelService.GetModelStatusAsync();
        return Ok(result);
    }

    /// <summary>Returns current model performance metrics.</summary>
    [HttpGet("metrics")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMetrics()
    {
        var result = await _modelService.GetModelMetricsAsync();
        return Ok(result);
    }

    /// <summary>Returns the currently deployed model version metadata.</summary>
    [HttpGet("version")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVersion()
    {
        var result = await _modelService.GetModelVersionAsync();
        return Ok(result);
    }

    /// <summary>Returns stored prediction history from the database.</summary>
[HttpGet("predictions")]
[ProducesResponseType(StatusCodes.Status200OK)]
public async Task<IActionResult> GetPredictions()
{
    var result = await _modelService.GetPredictionsAsync();
    return Ok(result);
}


/// <summary>Returns saved uncertain predictions from the database.</summary>
[HttpGet("saved-uncertain")]
[ProducesResponseType(StatusCodes.Status200OK)]
public async Task<IActionResult> GetSavedUncertain()
{
    var result = await _modelService.GetSavedUncertainPredictionsAsync();
    return Ok(result);
}
}
