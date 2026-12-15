using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CarRentalManagementApi.Data;
using CarRentalManagementApi.DTOs.Auth;
using CarRentalManagementApi.Models;
using CarRentalManagementApi.Services.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CarRentalManagementApi.Services.AuthServices;

public class AuthService : IAuthService
{
    private readonly CarRentalDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;

    public AuthService(
        CarRentalDbContext context,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task<ServiceResult<AuthResponseDto>> RegisterRenterAsync(RegisterRenterRequestDto dto)
    {
        var normalizedUsername = dto.Username.Trim();
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

        if (await _context.Users.AnyAsync(u => u.Username.ToLower() == normalizedUsername.ToLower()))
            return ServiceResult<AuthResponseDto>.Failure(ServiceErrorType.Conflict, "Username is already taken.");

        if (await _context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail) ||
            await _context.Renters.AnyAsync(r => r.Email.ToLower() == normalizedEmail))
            return ServiceResult<AuthResponseDto>.Failure(ServiceErrorType.Conflict, "Email is already registered.");

        if (await _context.Renters.AnyAsync(r => r.NationalID == dto.NationalID))
            return ServiceResult<AuthResponseDto>.Failure(ServiceErrorType.Conflict, "A renter with this NationalID already exists.");

        var renter = new Renter
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Address = dto.Address.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            Email = normalizedEmail,
            NationalID = dto.NationalID
        };

        var user = new User
        {
            Username = normalizedUsername,
            Email = normalizedEmail,
            Role = UserRoles.Renter,
            Renter = renter,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        return ServiceResult<AuthResponseDto>.Success(BuildAuthResponse(user));
    }

    public async Task<ServiceResult<UserDto>> RegisterAgencyAsync(RegisterAgencyRequestDto dto)
    {
        var normalizedUsername = dto.Username.Trim();
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

        if (await _context.Users.AnyAsync(u => u.Username.ToLower() == normalizedUsername.ToLower()))
            return ServiceResult<UserDto>.Failure(ServiceErrorType.Conflict, "Username is already taken.");

        if (await _context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail))
            return ServiceResult<UserDto>.Failure(ServiceErrorType.Conflict, "Email is already registered.");

        RentalAgency? agency = null;

        if (dto.ExistingRentalAgencyId.HasValue)
        {
            agency = await _context.RentalAgencies.FindAsync(dto.ExistingRentalAgencyId.Value);
            if (agency is null)
                return ServiceResult<UserDto>.Failure(ServiceErrorType.NotFound, "Specified RentalAgencyId does not exist.");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(dto.AgencyName) ||
                string.IsNullOrWhiteSpace(dto.AgencyAddress) ||
                string.IsNullOrWhiteSpace(dto.AgencyPhoneNumber) ||
                string.IsNullOrWhiteSpace(dto.OwnerName) ||
                string.IsNullOrWhiteSpace(dto.OwnerAddress))
            {
                return ServiceResult<UserDto>.Failure(
                    ServiceErrorType.Validation,
                    "Provide either ExistingRentalAgencyId or all agency profile fields (AgencyName, AgencyAddress, AgencyPhoneNumber, OwnerName, OwnerAddress).");
            }

            if (await _context.RentalAgencies.AnyAsync(a => a.Email.ToLower() == normalizedEmail))
                return ServiceResult<UserDto>.Failure(ServiceErrorType.Conflict, "An agency with this email already exists.");

            agency = new RentalAgency
            {
                Name = dto.AgencyName.Trim(),
                Address = dto.AgencyAddress.Trim(),
                PhoneNumber = dto.AgencyPhoneNumber.Trim(),
                Email = normalizedEmail,
                OwnerName = dto.OwnerName.Trim(),
                OwnerAddress = dto.OwnerAddress.Trim()
            };
        }

        var user = new User
        {
            Username = normalizedUsername,
            Email = normalizedEmail,
            Role = UserRoles.Agency,
            RentalAgency = dto.ExistingRentalAgencyId.HasValue ? null : agency,
            RentalAgencyId = dto.ExistingRentalAgencyId,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        return ServiceResult<UserDto>.Success(MapToUserDto(user));
    }

    public async Task<ServiceResult<UserDto>> RegisterAdminAsync(RegisterAdminRequestDto dto)
    {
        var normalizedUsername = dto.Username.Trim();
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

        if (await _context.Users.AnyAsync(u => u.Username.ToLower() == normalizedUsername.ToLower()))
            return ServiceResult<UserDto>.Failure(ServiceErrorType.Conflict, "Username is already taken.");

        if (await _context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail))
            return ServiceResult<UserDto>.Failure(ServiceErrorType.Conflict, "Email is already registered.");

        var user = new User
        {
            Username = normalizedUsername,
            Email = normalizedEmail,
            Role = UserRoles.Admin,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        return ServiceResult<UserDto>.Success(MapToUserDto(user));
    }

    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginRequestDto dto)
    {
        var identifier = dto.UsernameOrEmail.Trim().ToLowerInvariant();

        var user = await _context.Users
            .FirstOrDefaultAsync(u =>
                u.Username.ToLower() == identifier ||
                u.Email.ToLower() == identifier);

        if (user is null)
            return ServiceResult<AuthResponseDto>.Failure(ServiceErrorType.Unauthorized, "Invalid username/email or password.");

        var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
            return ServiceResult<AuthResponseDto>.Failure(ServiceErrorType.Unauthorized, "Invalid username/email or password.");

        return ServiceResult<AuthResponseDto>.Success(BuildAuthResponse(user));
    }

    public async Task<ServiceResult<IReadOnlyList<UserDto>>> GetAllUsersAsync()
    {
        var users = await _context.Users
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .Select(u => MapToUserDto(u))
            .ToListAsync();

        return ServiceResult<IReadOnlyList<UserDto>>.Success(users);
    }

    public async Task<ServiceResult<UserDto>> GetCurrentUserAsync(int userId)
    {
        var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            return ServiceResult<UserDto>.Failure(ServiceErrorType.NotFound, "User not found.");

        return ServiceResult<UserDto>.Success(MapToUserDto(user));
    }

    private AuthResponseDto BuildAuthResponse(User user)
    {
        var jwtKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT signing key is not configured.");
        var issuer = _configuration["Jwt:Issuer"] ?? "CarRentalManagementApi";
        var audience = _configuration["Jwt:Audience"] ?? "CarRentalManagementClient";
        var expirationMinutes = int.TryParse(_configuration["Jwt:ExpirationMinutes"], out var mins) ? mins : 120;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        if (user.RentalAgencyId.HasValue)
            claims.Add(new Claim("rentalAgencyId", user.RentalAgencyId.Value.ToString()));

        if (user.RenterId.HasValue)
            claims.Add(new Claim("renterId", user.RenterId.Value.ToString()));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds);

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt,
            User = MapToUserDto(user)
        };
    }

    private static UserDto MapToUserDto(User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        Role = user.Role,
        RentalAgencyId = user.RentalAgencyId,
        RenterId = user.RenterId,
        CreatedAt = user.CreatedAt
    };
}
