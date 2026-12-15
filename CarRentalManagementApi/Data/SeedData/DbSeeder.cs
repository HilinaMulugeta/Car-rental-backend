using CarRentalManagementApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementApi.Data.SeedData;

public static class DbSeeder
{
    public static async Task SeedAsync(CarRentalDbContext context, IPasswordHasher<User> passwordHasher)
    {
        if (!await context.RentalAgencies.AnyAsync())
        {
            var agencies = RentalAgencySeedData.GetSeedData();
            await context.RentalAgencies.AddRangeAsync(agencies);
            await context.SaveChangesAsync();
        }

        var existingAgencies = await context.RentalAgencies.OrderBy(a => a.Id).ToListAsync();

        if (!await context.Vehicles.AnyAsync() && existingAgencies.Count > 0)
        {
            var vehicles = VehicleSeedData.GetSeedData(existingAgencies);
            await context.Vehicles.AddRangeAsync(vehicles);
            await context.SaveChangesAsync();
        }

        if (!await context.Renters.AnyAsync())
        {
            var renters = RenterSeedData.GetSeedData();
            await context.Renters.AddRangeAsync(renters);
            await context.SaveChangesAsync();
        }

        var existingVehicles = await context.Vehicles.OrderBy(v => v.Id).ToListAsync();
        var existingRenters = await context.Renters.OrderBy(r => r.Id).ToListAsync();

        if (!await context.Rents.AnyAsync() && existingVehicles.Count > 2 && existingRenters.Count > 1)
        {
            var rents = RentSeedData.GetSeedData(existingVehicles, existingRenters);
            await context.Rents.AddRangeAsync(rents);
            await context.SaveChangesAsync();
        }

        if (!await context.Users.AnyAsync() && existingAgencies.Count > 0 && existingRenters.Count > 0)
        {
            var users = UserSeedData.GetSeedData(passwordHasher, existingAgencies, existingRenters);
            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }
    }
}
