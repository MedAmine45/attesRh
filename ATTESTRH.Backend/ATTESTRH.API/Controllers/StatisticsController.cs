using ATTESTRH.Core.DTOs;
using ATTESTRH.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ATTESTRH.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class StatisticsController : ControllerBase
{
    private readonly IStatisticsService _statisticsService;

    public StatisticsController(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    [HttpPost("access")]
    public async Task<ActionResult<AccessStatisticsDto>> GetAccessStatistics([FromBody] StatisticsRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var stats = await _statisticsService.GetAccessStatisticsAsync(request);
        return Ok(stats);
    }

    [HttpPost("attestations")]
    public async Task<ActionResult<AttestationStatisticsDto>> GetAttestationStatistics([FromBody] StatisticsRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var stats = await _statisticsService.GetAttestationStatisticsAsync(request);
        return Ok(stats);
    }

    [HttpPost("export")]
    public async Task<IActionResult> ExportStatistics([FromBody] StatisticsRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var export = await _statisticsService.ExportStatisticsToExcelAsync(request);
        return File(export.FileContent, export.ContentType, export.FileName);
    }
}
