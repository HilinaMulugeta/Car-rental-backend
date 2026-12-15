namespace CarRentalManagementApi.Models;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Agency = "Agency";
    public const string Renter = "Renter";

    public static readonly string[] All = [Admin, Agency, Renter];
}
