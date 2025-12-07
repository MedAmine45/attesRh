using ATTESTRH.Core.DTOs;
using ATTESTRH.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ATTESTRH.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("profile")]
    public async Task<ActionResult<UserProfileDto>> GetProfile()
    {
        var matricule = User.FindFirst("Matricule")?.Value;
        if (string.IsNullOrEmpty(matricule))
        {
            return Unauthorized();
        }

        var profile = await _userService.GetUserProfileAsync(matricule);
        if (profile == null)
        {
            return NotFound();
        }

        return Ok(profile);
    }

    [HttpGet("{matricule}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<UserDto>> GetUser(string matricule)
    {
        var user = await _userService.GetUserByMatriculeAsync(matricule);
        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    [HttpGet("is-admin")]
    public async Task<ActionResult<bool>> IsAdmin()
    {
        var matricule = User.FindFirst("Matricule")?.Value;
        if (string.IsNullOrEmpty(matricule))
        {
            return Unauthorized();
        }

        var isAdmin = await _userService.IsAdministratorAsync(matricule);
        return Ok(isAdmin);
    }
}
