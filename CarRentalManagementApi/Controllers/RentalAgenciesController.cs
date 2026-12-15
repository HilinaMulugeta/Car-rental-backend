using CarRentalManagementApi.DTOs.RentalAgencies;
using CarRentalManagementApi.Models;
using CarRentalManagementApi.Services.RentalAgencyServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagementApi.Controllers;

[Route("api/[controller]")]
public class RentalAgenciesController : ApiControllerBase
{
    private readonly IRentalAgencyService _agencyService;

    public RentalAgenciesController(IRentalAgencyService agencyService)
    {
        _agencyService = agencyService;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<RentalAgencyDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _agencyService.GetAllAsync();
        return Ok(result.Data);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RentalAgencyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _agencyService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(typeof(RentalAgencyDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateRentalAgencyDto dto)
    {
        var result = await _agencyService.CreateAsync(dto, CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Agency}")]
    [ProducesResponseType(typeof(RentalAgencyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRentalAgencyDto dto)
    {
        var result = await _agencyService.UpdateAsync(id, dto, CurrentUser);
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
        var result = await _agencyService.DeleteAsync(id, CurrentUser);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return NoContent();
    }
}
