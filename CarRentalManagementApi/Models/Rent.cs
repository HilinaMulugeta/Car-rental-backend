namespace CarRentalManagementApi.Models;

public class Rent
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public int RentalAgencyId { get; set; }
    public int RenterId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalPrice { get; set; }
    public RentalStatus RentalStatus { get; set; }

    public Vehicle? Vehicle { get; set; }
    public RentalAgency? RentalAgency { get; set; }
    public Renter? Renter { get; set; }
}
