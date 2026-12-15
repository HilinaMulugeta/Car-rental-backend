using CarRentalManagementApi.Models;
using Microsoft.AspNetCore.Identity;

namespace CarRentalManagementApi.Data.SeedData;

public static class UserSeedData
{
    public static List<User> GetSeedData(
        IPasswordHasher<User> passwordHasher,
        IReadOnlyList<RentalAgency> agencies,
        IReadOnlyList<Renter> renters)
    {
        var admin = new User
        {
            Username = "admin",
            Email = "admin@carrental.com",
            Role = UserRoles.Admin,
            CreatedAt = DateTime.UtcNow
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin@123");

        var agencyUser = new User
        {
            Username = "horizon_agency",
            Email = agencies[0].Email,
            Role = UserRoles.Agency,
            RentalAgencyId = agencies[0].Id,
            CreatedAt = DateTime.UtcNow
        };
        agencyUser.PasswordHash = passwordHasher.HashPassword(agencyUser, "Agency@123");

        var renterUser = new User
        {
            Username = "dawit_renter",
            Email = renters[0].Email,
            Role = UserRoles.Renter,
            RenterId = renters[0].Id,
            CreatedAt = DateTime.UtcNow
        };
        renterUser.PasswordHash = passwordHasher.HashPassword(renterUser, "Renter@123");

        return [admin, agencyUser, renterUser];
    }
}
