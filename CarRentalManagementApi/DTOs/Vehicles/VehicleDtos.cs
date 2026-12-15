using System.ComponentModel.DataAnnotations;

namespace CarRentalManagementApi.DTOs.Vehicles;

public class VehicleDto
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
    public bool IsAvailable { get; set; }
    public int RentalAgencyId { get; set; }
    public string? RentalAgencyName { get; set; }
}

public class CreateVehicleDto
{
    [Required, StringLength(100)]
    public string Brand { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Model { get; set; } = string.Empty;

    [Range(1900, 2100)]
    public int Year { get; set; }

    [Required, StringLength(30, MinimumLength = 3)]
    public string LicensePlate { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Color { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "PricePerDay must be greater than 0.")]
    public decimal PricePerDay { get; set; }

    public bool IsAvailable { get; set; } = true;

    [Range(1, int.MaxValue)]
    public int RentalAgencyId { get; set; }
}

public class UpdateVehicleDto
{
    [Required, StringLength(100)]
    public string Brand { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Model { get; set; } = string.Empty;

    [Range(1900, 2100)]
    public int Year { get; set; }

    [Required, StringLength(30, MinimumLength = 3)]
    public string LicensePlate { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Color { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "PricePerDay must be greater than 0.")]
    public decimal PricePerDay { get; set; }

    public bool IsAvailable { get; set; }
}

public class VehicleFilterDto
{
    public bool? IsAvailable { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int? RentalAgencyId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}
