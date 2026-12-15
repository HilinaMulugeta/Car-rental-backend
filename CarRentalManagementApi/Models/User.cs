namespace CarRentalManagementApi.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = UserRoles.Renter;
    public int? RentalAgencyId { get; set; }
    public int? RenterId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public RentalAgency? RentalAgency { get; set; }
    public Renter? Renter { get; set; }
}
