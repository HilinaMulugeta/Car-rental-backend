using CarRentalManagementApi.Models;

namespace CarRentalManagementApi.Data.SeedData;

public static class VehicleSeedData
{
    public static List<Vehicle> GetSeedData(IReadOnlyList<RentalAgency> agencies)
    {
        var horizonId = agencies[0].Id;
        var summitId = agencies.Count > 1 ? agencies[1].Id : agencies[0].Id;

        return
        [
            new Vehicle
            {
                Brand = "Toyota",
                Model = "Corolla",
                Year = 2023,
                LicensePlate = "AA-2-A10234",
                Color = "Silver",
                PricePerDay = 65.00m,
                IsAvailable = true,
                RentalAgencyId = horizonId
            },
            new Vehicle
            {
                Brand = "Hyundai",
                Model = "Tucson",
                Year = 2024,
                LicensePlate = "AA-2-B40912",
                Color = "Black",
                PricePerDay = 95.00m,
                IsAvailable = true,
                RentalAgencyId = horizonId
            },
            new Vehicle
            {
                Brand = "Suzuki",
                Model = "Swift",
                Year = 2022,
                LicensePlate = "AA-2-C78123",
                Color = "Blue",
                PricePerDay = 50.00m,
                IsAvailable = false,
                RentalAgencyId = summitId
            },
            new Vehicle
            {
                Brand = "Toyota",
                Model = "Land Cruiser Prado",
                Year = 2024,
                LicensePlate = "AA-2-D99011",
                Color = "White",
                PricePerDay = 160.00m,
                IsAvailable = true,
                RentalAgencyId = summitId
            }
        ];
    }
}
