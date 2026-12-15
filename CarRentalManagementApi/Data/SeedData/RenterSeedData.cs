using CarRentalManagementApi.Models;

namespace CarRentalManagementApi.Data.SeedData;

public static class RenterSeedData
{
    public static List<Renter> GetSeedData() =>
    [
        new Renter
        {
            FirstName = "Dawit",
            LastName = "Bekele",
            Address = "210 CMC Road, Addis Ababa",
            PhoneNumber = "+251933445566",
            Email = "dawit.bekele@example.com",
            NationalID = 100456789
        },
        new Renter
        {
            FirstName = "Hanna",
            LastName = "Girma",
            Address = "72 Piassa Street, Addis Ababa",
            PhoneNumber = "+251944556677",
            Email = "hanna.girma@example.com",
            NationalID = 100987654
        }
    ];
}
