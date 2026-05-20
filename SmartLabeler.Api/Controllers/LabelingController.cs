using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Shared.DTOs.Labels;
using System.Security.Claims;

namespace SmartLabeler.Api.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class LabelingController : ControllerBase
{
    private readonly ILabelingService _labelingService;

    public LabelingController(ILabelingService labelingService)
    {
        _labelingService = labelingService;
    }


    [HttpGet("next")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetNext()
    {
        var result = await _labelingService.GetNextImageForLabelingAsync();
        return result.Succeeded ? Ok(result) : NotFound(result);
    }

    
    [HttpPost("submit")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Submit([FromBody] SubmitLabelDto submitDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var result = await _labelingService.SubmitLabelAsync(submitDto, userId);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    
    [HttpPut("{imageId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(int imageId, [FromBody] SubmitLabelDto updateDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var result = await _labelingService.UpdateLabelAsync(imageId, updateDto, userId);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }


    [HttpDelete("{imageId}")]
    public async Task<IActionResult> Delete(int imageId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var result = await _labelingService.DeleteLabelAsync(imageId, userId);
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null) return Unauthorized();

        var result = await _labelingService.GetLabelingHistoryAsync(userId);
        return Ok(result);
    }

[HttpGet("export-csv")]
[ProducesResponseType(StatusCodes.Status200OK)]
public async Task<IActionResult> ExportCsv()
{
    var bytes = await _labelingService.ExportLabelsCsvAsync();

    return File(
        bytes,
        "text/csv",
        $"labels-{DateTime.UtcNow:yyyyMMddHHmmss}.csv"
    );
}

}
