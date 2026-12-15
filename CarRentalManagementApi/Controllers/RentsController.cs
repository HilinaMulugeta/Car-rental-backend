using CarRentalManagementApi.DTOs.Rents;
using CarRentalManagementApi.Models;
using CarRentalManagementApi.Services.RentServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagementApi.Controllers;

[Route("api/[controller]")]
[Authorize]
public class RentsController : ApiControllerBase
{
    private readonly IRentService _rentService;

    public RentsController(IRentService rentService)
    {
        _rentService = rentService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _rentService.GetAllAsync(CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return Ok(result.Data);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _rentService.GetByIdAsync(id, CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return Ok(result.Data);
    }

    [HttpPost]
    [ProducesResponseType(typeof(RentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateRentDto dto)
    {
        var result = await _rentService.CreateAsync(dto, CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(RentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateRentStatusDto dto)
    {
        var result = await _rentService.UpdateStatusAsync(id, dto, CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return Ok(result.Data);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _rentService.DeleteAsync(id, CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return NoContent();
    }
}
