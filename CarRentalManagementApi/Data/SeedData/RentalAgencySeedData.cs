using CarRentalManagementApi.Models;

namespace CarRentalManagementApi.Data.SeedData;

public static class RentalAgencySeedData
{
    public static List<RentalAgency> GetSeedData() =>
    [
        new RentalAgency
        {
            Name = "Horizon Auto Rentals",
            Address = "120 Bole Road, Addis Ababa",
            PhoneNumber = "+251911223344",
            Email = "contact@horizonrentals.com",
            OwnerName = "Abebe Kebede",
            OwnerAddress = "45 Kazanchis, Addis Ababa"
        },
        new RentalAgency
        {
            Name = "Summit Fleet Solutions",
            Address = "88 Churchill Avenue, Addis Ababa",
            PhoneNumber = "+251922334455",
            Email = "info@summitfleet.com",
            OwnerName = "Sara Tesfaye",
            OwnerAddress = "19 Old Airport, Addis Ababa"
        }
    ];
}
