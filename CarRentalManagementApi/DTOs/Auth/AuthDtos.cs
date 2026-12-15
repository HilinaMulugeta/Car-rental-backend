using System.ComponentModel.DataAnnotations;

namespace CarRentalManagementApi.DTOs.Auth;

public class RegisterRenterRequestDto
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "NationalID must be a positive integer.")]
    public int NationalID { get; set; }
}

public class RegisterAgencyRequestDto
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    // Optional: link to an existing RentalAgencyId, or provide details to create a new agency
    public int? ExistingRentalAgencyId { get; set; }

    [StringLength(150)]
    public string? AgencyName { get; set; }

    [StringLength(250)]
    public string? AgencyAddress { get; set; }

    [Phone, StringLength(30)]
    public string? AgencyPhoneNumber { get; set; }

    [StringLength(150)]
    public string? OwnerName { get; set; }

    [StringLength(250)]
    public string? OwnerAddress { get; set; }
}

public class RegisterAdminRequestDto
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}

public class LoginRequestDto
{
    [Required]
    public string UsernameOrEmail { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserDto User { get; set; } = new();
}

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? RentalAgencyId { get; set; }
    public int? RenterId { get; set; }
    public DateTime CreatedAt { get; set; }
}
