using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLabeler.Core.Service.Abstraction.Interfaces;

namespace SmartLabeler.Api.Controllers;

/// <summary>
/// System Health and Maintenance Management
/// </summary>
[Authorize] // Should be [Authorize(Roles = "Admin")] in production
[Route("api/[controller]")]
[ApiController]
public class SystemController : ControllerBase
{
    private readonly ISystemService _systemService;

    public SystemController(ISystemService systemService)
    {
        _systemService = systemService;
    }

   
    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHealth()
    {
        var result = await _systemService.GetHealthStatusAsync();
        return Ok(result);
    }

    //[HttpGet("logs")]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //public async Task<IActionResult> GetLogs([FromQuery] int count = 100)
    //{
    //    var result = await _systemService.GetSystemLogsAsync(count);
    //    return Ok(result);
    //}

    
    //[HttpPost("clear-cache")]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status400BadRequest)]
    //public async Task<IActionResult> ClearCache()
    //{
    //    var result = await _systemService.ClearSystemCacheAsync();
    //    return result.Succeeded ? Ok(result) : BadRequest(result);
    //}
}
