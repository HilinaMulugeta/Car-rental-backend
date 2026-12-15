using CarRentalManagementApi.Models;

namespace CarRentalManagementApi.Data.SeedData;

public static class RentSeedData
{
    public static List<Rent> GetSeedData(
        IReadOnlyList<Vehicle> vehicles,
        IReadOnlyList<Renter> renters)
    {
        var start1 = new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);
        var end1 = new DateTime(2026, 12, 4, 9, 0, 0, DateTimeKind.Utc);

        var start2 = new DateTime(2026, 12, 8, 10, 0, 0, DateTimeKind.Utc);
        var end2 = new DateTime(2026, 12, 12, 10, 0, 0, DateTimeKind.Utc);

        return
        [
            new Rent
            {
                VehicleId = vehicles[0].Id,
                RentalAgencyId = vehicles[0].RentalAgencyId,
                RenterId = renters[0].Id,
                StartDate = start1,
                EndDate = end1,
                TotalPrice = vehicles[0].PricePerDay * 3,
                RentalStatus = RentalStatus.Completed
            },
            new Rent
            {
                VehicleId = vehicles[2].Id,
                RentalAgencyId = vehicles[2].RentalAgencyId,
                RenterId = renters[1].Id,
                StartDate = start2,
                EndDate = end2,
                TotalPrice = vehicles[2].PricePerDay * 4,
                RentalStatus = RentalStatus.Active
            }
        ];
    }
}
