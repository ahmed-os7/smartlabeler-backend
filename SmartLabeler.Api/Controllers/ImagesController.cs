
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Shared.DTOs.Images;
using System.Security.Claims;

namespace SmartLabeler.Api.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class ImagesController : ControllerBase
{
    private readonly IImageService _imageService;

    public ImagesController(IImageService imageService)
    {
        _imageService = imageService;
    }

    [HttpPost("upload")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Upload([FromForm] UploadImageDto uploadDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userId == null)
            return Unauthorized();

        var result = await _imageService.UploadImagesAsync(uploadDto, userId);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ImageQueryDto queryDto)
    {
        var result = await _imageService.GetImagesAsync(queryDto);

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _imageService.GetImageByIdAsync(id);

        return result.Succeeded ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _imageService.DeleteImageAsync(id);

        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpGet("labeled")]
    public async Task<IActionResult> GetLabeled(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _imageService.GetLabeledImagesAsync(pageNumber, pageSize);

        return Ok(result);
    }

    [HttpGet("unlabeled")]
    public async Task<IActionResult> GetUnlabeled(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _imageService.GetUnlabeledImagesAsync(pageNumber, pageSize);

        return Ok(result);
    }

    [HttpGet("count")]
    public async Task<IActionResult> GetTotalCount()
    {
        var result = await _imageService.GetTotalCountAsync();

        return Ok(result);
    }

    [HttpGet("labeled/count")]
    public async Task<IActionResult> GetLabeledCount()
    {
        var result = await _imageService.GetLabeledCountAsync();

        return Ok(result);
    }

    [HttpGet("unlabeled/count")]
    public async Task<IActionResult> GetUnlabeledCount()
    {
        var result = await _imageService.GetUnlabeledCountAsync();

        return Ok(result);
    }
}
