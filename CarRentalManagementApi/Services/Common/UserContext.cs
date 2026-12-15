using System.Security.Claims;
using CarRentalManagementApi.Models;

namespace CarRentalManagementApi.Services.Common;

public class UserContext
{
    public int UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public int? RentalAgencyId { get; init; }
    public int? RenterId { get; init; }

    public bool IsAdmin => Role == UserRoles.Admin;
    public bool IsAgency => Role == UserRoles.Agency;
    public bool IsRenter => Role == UserRoles.Renter;

    public static UserContext FromClaimsPrincipal(ClaimsPrincipal user)
    {
        var userIdStr = user.FindFirstValue(ClaimTypes.NameIdentifier);
        var agencyIdStr = user.FindFirstValue("rentalAgencyId");
        var renterIdStr = user.FindFirstValue("renterId");

        return new UserContext
        {
            UserId = int.TryParse(userIdStr, out var uid) ? uid : 0,
            Username = user.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
            Role = user.FindFirstValue(ClaimTypes.Role) ?? string.Empty,
            RentalAgencyId = int.TryParse(agencyIdStr, out var aid) ? aid : null,
            RenterId = int.TryParse(renterIdStr, out var rid) ? rid : null
        };
    }
}
