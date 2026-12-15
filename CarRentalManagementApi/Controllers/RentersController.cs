using CarRentalManagementApi.DTOs.Renters;
using CarRentalManagementApi.Models;
using CarRentalManagementApi.Services.Common;
using CarRentalManagementApi.Services.RenterServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagementApi.Controllers;

[Route("api/[controller]")]
[Authorize]
public class RentersController : ApiControllerBase
{
    private readonly IRenterService _renterService;

    public RentersController(IRenterService renterService)
    {
        _renterService = renterService;
    }

    [HttpGet]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Agency}")]
    [ProducesResponseType(typeof(IReadOnlyList<RenterDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _renterService.GetAllAsync(CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return Ok(result.Data);
    }

    [HttpGet("me")]
    [Authorize(Roles = UserRoles.Renter)]
    [ProducesResponseType(typeof(RenterDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyProfile()
    {
        if (!CurrentUser.RenterId.HasValue)
            return ToErrorResponse(ServiceResult.Failure(ServiceErrorType.Forbidden, "Renter profile is not linked to this account."));

        var result = await _renterService.GetByIdAsync(CurrentUser.RenterId.Value, CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return Ok(result.Data);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RenterDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _renterService.GetByIdAsync(id, CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(typeof(RenterDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateRenterDto dto)
    {
        var result = await _renterService.CreateAsync(dto, CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Renter}")]
    [ProducesResponseType(typeof(RenterDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRenterDto dto)
    {
        var result = await _renterService.UpdateAsync(id, dto, CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return Ok(result.Data);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _renterService.DeleteAsync(id, CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return NoContent();
    }
}
