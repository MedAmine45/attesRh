using ATTESTRH.Core.DTOs;
using ATTESTRH.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ATTESTRH.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUserService _userService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthController(
        IAuthService authService,
        IUserService userService,
        IHttpContextAccessor httpContextAccessor)
    {
        _authService = authService;
        _userService = userService;
        _httpContextAccessor = httpContextAccessor;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var response = await _authService.LoginAsync(request);

        // Logger l'accès
        var user = await _userService.GetUserByMatriculeAsync(request.Matricule);
        if (user != null)
        {
            var ipAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var userAgent = _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString() ?? "Unknown";
            await _authService.LogAccessAsync(user.Id, ipAddress, userAgent, "LOGIN");
        }

        return Ok(response);
    }

    [HttpPost("validate")]
    public async Task<ActionResult<TokenValidationResultDto>> ValidateToken([FromBody] string token)
    {
        var result = await _authService.ValidateTokenAsync(token);
        return Ok(result);
    }
}
