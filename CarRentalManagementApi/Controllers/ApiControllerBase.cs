using CarRentalManagementApi.Services.Common;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagementApi.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected UserContext CurrentUser => UserContext.FromClaimsPrincipal(User);

    protected IActionResult ToErrorResponse(ServiceResult result)
    {
        var statusCode = result.ErrorType switch
        {
            ServiceErrorType.Validation => StatusCodes.Status400BadRequest,
            ServiceErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ServiceErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ServiceErrorType.NotFound => StatusCodes.Status404NotFound,
            ServiceErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(
            detail: result.ErrorMessage,
            statusCode: statusCode,
            title: result.ErrorType.ToString());
    }
}
