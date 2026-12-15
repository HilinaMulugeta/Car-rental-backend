using CarRentalManagementApi.DTOs.Auth;
using CarRentalManagementApi.Models;
using CarRentalManagementApi.Services.AuthServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagementApi.Controllers;

[Route("api/[controller]")]
public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterRenterRequestDto dto)
    {
        var result = await _authService.RegisterRenterAsync(dto);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return CreatedAtAction(nameof(Me), result.Data);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return Ok(result.Data);
    }

    [HttpPost("register-agency")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterAgency([FromBody] RegisterAgencyRequestDto dto)
    {
        var result = await _authService.RegisterAgencyAsync(dto);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return StatusCode(StatusCodes.Status201Created, result.Data);
    }

    [HttpPost("register-admin")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterAdmin([FromBody] RegisterAdminRequestDto dto)
    {
        var result = await _authService.RegisterAdminAsync(dto);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return StatusCode(StatusCodes.Status201Created, result.Data);
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me()
    {
        var result = await _authService.GetCurrentUserAsync(CurrentUser.UserId);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return Ok(result.Data);
    }

    [HttpGet("users")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(typeof(IReadOnlyList<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsers()
    {
        var result = await _authService.GetAllUsersAsync();
        return Ok(result.Data);
    }
}
