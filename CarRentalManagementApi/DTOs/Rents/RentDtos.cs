using System.ComponentModel.DataAnnotations;
using CarRentalManagementApi.Models;

namespace CarRentalManagementApi.DTOs.Rents;

public class RentDto
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string? VehicleLabel { get; set; }
    public int RentalAgencyId { get; set; }
    public string? RentalAgencyName { get; set; }
    public int RenterId { get; set; }
    public string? RenterName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalPrice { get; set; }
    public RentalStatus RentalStatus { get; set; }
}

public class CreateRentDto : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int VehicleId { get; set; }

    // Optional when caller is a Renter (taken from JWT claim); required/used when Admin creates a rent
    public int? RenterId { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate <= StartDate)
        {
            yield return new ValidationResult(
                "EndDate must be after StartDate.",
                [nameof(EndDate), nameof(StartDate)]);
        }

        if (StartDate.ToUniversalTime().Date < DateTime.UtcNow.Date)
        {
            yield return new ValidationResult(
                "StartDate cannot be in the past.",
                [nameof(StartDate)]);
        }
    }
}

public class UpdateRentStatusDto
{
    [Required]
    [EnumDataType(typeof(RentalStatus))]
    public RentalStatus RentalStatus { get; set; }
}
