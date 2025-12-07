using ATTESTRH.Core.DTOs;
using ATTESTRH.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ATTESTRH.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttestationsController : ControllerBase
{
    private readonly IAttestationService _attestationService;
    private readonly IUserService _userService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AttestationsController(
        IAttestationService attestationService,
        IUserService userService,
        IHttpContextAccessor httpContextAccessor)
    {
        _attestationService = attestationService;
        _userService = userService;
        _httpContextAccessor = httpContextAccessor;
    }

    [HttpGet("templates")]
    public async Task<ActionResult<List<AttestationTemplateDto>>> GetTemplates()
    {
        var matricule = User.FindFirst("Matricule")?.Value;
        if (string.IsNullOrEmpty(matricule))
        {
            return Unauthorized();
        }

        var templates = await _attestationService.GetAvailableTemplatesAsync(matricule);
        return Ok(templates);
    }

    [HttpPost("generate")]
    public async Task<IActionResult> GenerateAttestation([FromBody] GenerateAttestationRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var matricule = User.FindFirst("Matricule")?.Value;
        if (string.IsNullOrEmpty(matricule))
        {
            return Unauthorized();
        }

        var ipAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        var userAgent = _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString() ?? "Unknown";

        var pdfBytes = await _attestationService.GenerateAttestationAsync(request, matricule, ipAddress, userAgent);

        return File(pdfBytes, "application/pdf", $"attestation_{request.AttestationCode}_{DateTime.Now:yyyyMMdd}.pdf");
    }

    [HttpGet("history")]
    public async Task<ActionResult<List<AttestationHistoryDto>>> GetHistory([FromQuery] int limit = 10)
    {
        var matricule = User.FindFirst("Matricule")?.Value;
        if (string.IsNullOrEmpty(matricule))
        {
            return Unauthorized();
        }

        var history = await _attestationService.GetUserHistoryAsync(matricule, limit);
        return Ok(history);
    }

    [HttpPost("search")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<PagedResultDto<AttestationHistoryDto>>> SearchHistory(
        [FromBody] AttestationSearchRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _attestationService.SearchHistoryAsync(request);
        return Ok(result);
    }
}
