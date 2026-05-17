//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using SmartLabeler.Core.Service.Abstraction.Interfaces;
//using SmartLabeler.Shared.DTOs.Settings;

//namespace SmartLabeler.Api.Controllers;

///// <summary>
///// Global System Settings Management
///// </summary>
//[Authorize] // Should be [Authorize(Roles = "Admin")] in production
//[Route("api/[controller]")]
//[ApiController]
//public class SettingsController : ControllerBase
//{
//    private readonly ISettingsService _settingsService;

//    public SettingsController(ISettingsService settingsService)
//    {
//        _settingsService = settingsService;
//    }

    
//    [HttpGet]
//    [ProducesResponseType(StatusCodes.Status200OK)]
//    public async Task<IActionResult> GetAll()
//    {
//        var result = await _settingsService.GetAllSettingsAsync();
//        return Ok(result);
//    }

   
//    [HttpGet("{key}")]
//    [ProducesResponseType(StatusCodes.Status200OK)]
//    [ProducesResponseType(StatusCodes.Status404NotFound)]
//    public async Task<IActionResult> GetByKey(string key)
//    {
//        var result = await _settingsService.GetSettingByKeyAsync(key);
//        return result.Succeeded ? Ok(result) : NotFound(result);
//    }

   
//    [HttpGet("category/{category}")]
//    [ProducesResponseType(StatusCodes.Status200OK)]
//    public async Task<IActionResult> GetByCategory(string category)
//    {
//        var result = await _settingsService.GetSettingsByCategoryAsync(category);
//        return Ok(result);
//    }

 
//    [HttpPut]
//    [ProducesResponseType(StatusCodes.Status200OK)]
//    [ProducesResponseType(StatusCodes.Status400BadRequest)]
//    public async Task<IActionResult> Update([FromBody] SettingsDto settingsDto)
//    {
//        var result = await _settingsService.UpdateSettingAsync(settingsDto);
//        return result.Succeeded ? Ok(result) : BadRequest(result);
//    }
//}
