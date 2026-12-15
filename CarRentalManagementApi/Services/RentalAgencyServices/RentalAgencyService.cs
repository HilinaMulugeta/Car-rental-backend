using CarRentalManagementApi.Data;
using CarRentalManagementApi.DTOs.RentalAgencies;
using CarRentalManagementApi.Models;
using CarRentalManagementApi.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementApi.Services.RentalAgencyServices;

public class RentalAgencyService : IRentalAgencyService
{
    private readonly CarRentalDbContext _context;

    public RentalAgencyService(CarRentalDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<IReadOnlyList<RentalAgencyDto>>> GetAllAsync()
    {
        var agencies = await _context.RentalAgencies
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .Select(a => MapToDto(a))
            .ToListAsync();

        return ServiceResult<IReadOnlyList<RentalAgencyDto>>.Success(agencies);
    }

    public async Task<ServiceResult<RentalAgencyDto>> GetByIdAsync(int id)
    {
        var agency = await _context.RentalAgencies.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        if (agency is null)
            return ServiceResult<RentalAgencyDto>.Failure(ServiceErrorType.NotFound, $"RentalAgency with ID {id} was not found.");

        return ServiceResult<RentalAgencyDto>.Success(MapToDto(agency));
    }

    public async Task<ServiceResult<RentalAgencyDto>> CreateAsync(CreateRentalAgencyDto dto, UserContext actor)
    {
        if (!actor.IsAdmin)
            return ServiceResult<RentalAgencyDto>.Failure(ServiceErrorType.Forbidden, "Only Admins can create rental agencies.");

        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        if (await _context.RentalAgencies.AnyAsync(a => a.Email.ToLower() == normalizedEmail))
            return ServiceResult<RentalAgencyDto>.Failure(ServiceErrorType.Conflict, $"A rental agency with email '{normalizedEmail}' already exists.");

        var agency = new RentalAgency
        {
            Name = dto.Name.Trim(),
            Address = dto.Address.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            Email = normalizedEmail,
            OwnerName = dto.OwnerName.Trim(),
            OwnerAddress = dto.OwnerAddress.Trim()
        };

        await _context.RentalAgencies.AddAsync(agency);
        await _context.SaveChangesAsync();

        return ServiceResult<RentalAgencyDto>.Success(MapToDto(agency));
    }

    public async Task<ServiceResult<RentalAgencyDto>> UpdateAsync(int id, UpdateRentalAgencyDto dto, UserContext actor)
    {
        if (!actor.IsAdmin && !(actor.IsAgency && actor.RentalAgencyId == id))
            return ServiceResult<RentalAgencyDto>.Failure(ServiceErrorType.Forbidden, "You are not authorized to update this rental agency.");

        var agency = await _context.RentalAgencies.FindAsync(id);
        if (agency is null)
            return ServiceResult<RentalAgencyDto>.Failure(ServiceErrorType.NotFound, $"RentalAgency with ID {id} was not found.");

        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        if (await _context.RentalAgencies.AnyAsync(a => a.Id != id && a.Email.ToLower() == normalizedEmail))
            return ServiceResult<RentalAgencyDto>.Failure(ServiceErrorType.Conflict, $"A rental agency with email '{normalizedEmail}' already exists.");

        agency.Name = dto.Name.Trim();
        agency.Address = dto.Address.Trim();
        agency.PhoneNumber = dto.PhoneNumber.Trim();
        agency.Email = normalizedEmail;
        agency.OwnerName = dto.OwnerName.Trim();
        agency.OwnerAddress = dto.OwnerAddress.Trim();

        await _context.SaveChangesAsync();

        return ServiceResult<RentalAgencyDto>.Success(MapToDto(agency));
    }

    public async Task<ServiceResult> DeleteAsync(int id, UserContext actor)
    {
        if (!actor.IsAdmin)
            return ServiceResult.Failure(ServiceErrorType.Forbidden, "Only Admins can delete rental agencies.");

        var agency = await _context.RentalAgencies.FindAsync(id);
        if (agency is null)
            return ServiceResult.Failure(ServiceErrorType.NotFound, $"RentalAgency with ID {id} was not found.");

        if (await _context.Vehicles.AnyAsync(v => v.RentalAgencyId == id) ||
            await _context.Rents.AnyAsync(r => r.RentalAgencyId == id))
        {
            return ServiceResult.Failure(ServiceErrorType.Conflict, "Cannot delete a rental agency that still has vehicles or rental records.");
        }

        _context.RentalAgencies.Remove(agency);
        await _context.SaveChangesAsync();

        return ServiceResult.Success();
    }

    private static RentalAgencyDto MapToDto(RentalAgency agency) => new()
    {
        Id = agency.Id,
        Name = agency.Name,
        Address = agency.Address,
        PhoneNumber = agency.PhoneNumber,
        Email = agency.Email,
        OwnerName = agency.OwnerName,
        OwnerAddress = agency.OwnerAddress
    };
}
