using CarRentalManagementApi.Data;
using CarRentalManagementApi.DTOs.Renters;
using CarRentalManagementApi.Models;
using CarRentalManagementApi.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementApi.Services.RenterServices;

public class RenterService : IRenterService
{
    private readonly CarRentalDbContext _context;

    public RenterService(CarRentalDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<IReadOnlyList<RenterDto>>> GetAllAsync(UserContext actor)
    {
        if (actor.IsAdmin)
        {
            var all = await _context.Renters
                .AsNoTracking()
                .OrderBy(r => r.Id)
                .Select(r => MapToDto(r))
                .ToListAsync();
            return ServiceResult<IReadOnlyList<RenterDto>>.Success(all);
        }

        if (actor.IsAgency && actor.RentalAgencyId.HasValue)
        {
            var agencyRenters = await _context.Renters
                .AsNoTracking()
                .Where(r => r.Rents.Any(rent => rent.RentalAgencyId == actor.RentalAgencyId.Value))
                .OrderBy(r => r.Id)
                .Select(r => MapToDto(r))
                .ToListAsync();
            return ServiceResult<IReadOnlyList<RenterDto>>.Success(agencyRenters);
        }

        return ServiceResult<IReadOnlyList<RenterDto>>.Failure(
            ServiceErrorType.Forbidden,
            "Only Admins or Agencies can list renters.");
    }

    public async Task<ServiceResult<RenterDto>> GetByIdAsync(int id, UserContext actor)
    {
        var renter = await _context.Renters.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
        if (renter is null)
            return ServiceResult<RenterDto>.Failure(ServiceErrorType.NotFound, $"Renter with ID {id} was not found.");

        if (actor.IsRenter && actor.RenterId != id)
            return ServiceResult<RenterDto>.Failure(ServiceErrorType.Forbidden, "You can only view your own renter profile.");

        if (actor.IsAgency)
        {
            var hasAgencyRent = actor.RentalAgencyId.HasValue &&
                await _context.Rents.AnyAsync(r => r.RenterId == id && r.RentalAgencyId == actor.RentalAgencyId.Value);
            if (!hasAgencyRent)
                return ServiceResult<RenterDto>.Failure(ServiceErrorType.Forbidden, "You can only view renters who have rented from your agency.");
        }

        return ServiceResult<RenterDto>.Success(MapToDto(renter));
    }

    public async Task<ServiceResult<RenterDto>> CreateAsync(CreateRenterDto dto, UserContext actor)
    {
        if (!actor.IsAdmin)
            return ServiceResult<RenterDto>.Failure(ServiceErrorType.Forbidden, "Only Admins can directly create renter records.");

        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        if (await _context.Renters.AnyAsync(r => r.Email.ToLower() == normalizedEmail))
            return ServiceResult<RenterDto>.Failure(ServiceErrorType.Conflict, $"A renter with email '{normalizedEmail}' already exists.");

        if (await _context.Renters.AnyAsync(r => r.NationalID == dto.NationalID))
            return ServiceResult<RenterDto>.Failure(ServiceErrorType.Conflict, $"A renter with NationalID '{dto.NationalID}' already exists.");

        var renter = new Renter
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Address = dto.Address.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            Email = normalizedEmail,
            NationalID = dto.NationalID
        };

        await _context.Renters.AddAsync(renter);
        await _context.SaveChangesAsync();

        return ServiceResult<RenterDto>.Success(MapToDto(renter));
    }

    public async Task<ServiceResult<RenterDto>> UpdateAsync(int id, UpdateRenterDto dto, UserContext actor)
    {
        if (!actor.IsAdmin && !(actor.IsRenter && actor.RenterId == id))
            return ServiceResult<RenterDto>.Failure(ServiceErrorType.Forbidden, "You are not authorized to update this renter profile.");

        var renter = await _context.Renters.FindAsync(id);
        if (renter is null)
            return ServiceResult<RenterDto>.Failure(ServiceErrorType.NotFound, $"Renter with ID {id} was not found.");

        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        if (await _context.Renters.AnyAsync(r => r.Id != id && r.Email.ToLower() == normalizedEmail))
            return ServiceResult<RenterDto>.Failure(ServiceErrorType.Conflict, $"A renter with email '{normalizedEmail}' already exists.");

        if (await _context.Renters.AnyAsync(r => r.Id != id && r.NationalID == dto.NationalID))
            return ServiceResult<RenterDto>.Failure(ServiceErrorType.Conflict, $"A renter with NationalID '{dto.NationalID}' already exists.");

        renter.FirstName = dto.FirstName.Trim();
        renter.LastName = dto.LastName.Trim();
        renter.Address = dto.Address.Trim();
        renter.PhoneNumber = dto.PhoneNumber.Trim();
        renter.Email = normalizedEmail;
        renter.NationalID = dto.NationalID;

        await _context.SaveChangesAsync();

        return ServiceResult<RenterDto>.Success(MapToDto(renter));
    }

    public async Task<ServiceResult> DeleteAsync(int id, UserContext actor)
    {
        if (!actor.IsAdmin)
            return ServiceResult.Failure(ServiceErrorType.Forbidden, "Only Admins can delete renter records.");

        var renter = await _context.Renters.FindAsync(id);
        if (renter is null)
            return ServiceResult.Failure(ServiceErrorType.NotFound, $"Renter with ID {id} was not found.");

        if (await _context.Rents.AnyAsync(r => r.RenterId == id))
            return ServiceResult.Failure(ServiceErrorType.Conflict, "Cannot delete a renter who has existing rental records.");

        _context.Renters.Remove(renter);
        await _context.SaveChangesAsync();

        return ServiceResult.Success();
    }

    private static RenterDto MapToDto(Renter renter) => new()
    {
        Id = renter.Id,
        FirstName = renter.FirstName,
        LastName = renter.LastName,
        Address = renter.Address,
        PhoneNumber = renter.PhoneNumber,
        Email = renter.Email,
        NationalID = renter.NationalID
    };
}
