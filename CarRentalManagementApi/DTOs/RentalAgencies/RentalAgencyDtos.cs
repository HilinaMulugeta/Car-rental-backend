using System.ComponentModel.DataAnnotations;

namespace CarRentalManagementApi.DTOs.RentalAgencies;

public class RentalAgencyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string OwnerAddress { get; set; } = string.Empty;
}

public class CreateRentalAgencyDto
{
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string OwnerName { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string OwnerAddress { get; set; } = string.Empty;
}

public class UpdateRentalAgencyDto : CreateRentalAgencyDto
{
}
