using CarRentalManagementApi.Data;
using CarRentalManagementApi.DTOs.Rents;
using CarRentalManagementApi.Models;
using CarRentalManagementApi.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementApi.Services.RentServices;

public class RentService : IRentService
{
    private readonly CarRentalDbContext _context;

    public RentService(CarRentalDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<IReadOnlyList<RentDto>>> GetAllAsync(UserContext actor)
    {
        var query = _context.Rents
            .AsNoTracking()
            .Include(r => r.Vehicle)
            .Include(r => r.RentalAgency)
            .Include(r => r.Renter)
            .AsQueryable();

        if (actor.IsAgency)
        {
            if (!actor.RentalAgencyId.HasValue)
                return ServiceResult<IReadOnlyList<RentDto>>.Failure(ServiceErrorType.Forbidden, "Agency account is not linked to a RentalAgency.");

            query = query.Where(r => r.RentalAgencyId == actor.RentalAgencyId.Value);
        }
        else if (actor.IsRenter)
        {
            if (!actor.RenterId.HasValue)
                return ServiceResult<IReadOnlyList<RentDto>>.Failure(ServiceErrorType.Forbidden, "Renter account is not linked to a Renter profile.");

            query = query.Where(r => r.RenterId == actor.RenterId.Value);
        }

        var rents = await query
            .OrderByDescending(r => r.Id)
            .Select(r => MapToDto(r))
            .ToListAsync();

        return ServiceResult<IReadOnlyList<RentDto>>.Success(rents);
    }

    public async Task<ServiceResult<RentDto>> GetByIdAsync(int id, UserContext actor)
    {
        var rent = await _context.Rents
            .AsNoTracking()
            .Include(r => r.Vehicle)
            .Include(r => r.RentalAgency)
            .Include(r => r.Renter)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rent is null)
            return ServiceResult<RentDto>.Failure(ServiceErrorType.NotFound, $"Rent with ID {id} was not found.");

        if (actor.IsAgency && rent.RentalAgencyId != actor.RentalAgencyId)
            return ServiceResult<RentDto>.Failure(ServiceErrorType.Forbidden, "You can only view rentals for your own agency.");

        if (actor.IsRenter && rent.RenterId != actor.RenterId)
            return ServiceResult<RentDto>.Failure(ServiceErrorType.Forbidden, "You can only view your own rentals.");

        return ServiceResult<RentDto>.Success(MapToDto(rent));
    }

    public async Task<ServiceResult<RentDto>> CreateAsync(CreateRentDto dto, UserContext actor)
    {
        int targetRenterId;
        if (actor.IsRenter)
        {
            if (!actor.RenterId.HasValue)
                return ServiceResult<RentDto>.Failure(ServiceErrorType.Forbidden, "Renter account is not linked to a Renter profile.");

            if (dto.RenterId.HasValue && dto.RenterId.Value != actor.RenterId.Value)
                return ServiceResult<RentDto>.Failure(ServiceErrorType.Forbidden, "Renters can only create bookings for themselves.");

            targetRenterId = actor.RenterId.Value;
        }
        else
        {
            if (!dto.RenterId.HasValue || dto.RenterId.Value <= 0)
                return ServiceResult<RentDto>.Failure(ServiceErrorType.Validation, "RenterId is required when creating a rental as Admin or Agency.");

            targetRenterId = dto.RenterId.Value;
        }

        var vehicle = await _context.Vehicles
            .Include(v => v.RentalAgency)
            .FirstOrDefaultAsync(v => v.Id == dto.VehicleId);

        if (vehicle is null)
            return ServiceResult<RentDto>.Failure(ServiceErrorType.NotFound, $"Vehicle with ID {dto.VehicleId} was not found.");

        if (actor.IsAgency && vehicle.RentalAgencyId != actor.RentalAgencyId)
            return ServiceResult<RentDto>.Failure(ServiceErrorType.Forbidden, "Agencies can only create rentals for their own vehicles.");

        var renter = await _context.Renters.FindAsync(targetRenterId);
        if (renter is null)
            return ServiceResult<RentDto>.Failure(ServiceErrorType.NotFound, $"Renter with ID {targetRenterId} was not found.");

        if (!vehicle.IsAvailable)
            return ServiceResult<RentDto>.Failure(ServiceErrorType.Conflict, "Vehicle is currently unavailable for rent.");

        var startUtc = dto.StartDate.Kind == DateTimeKind.Utc
            ? dto.StartDate
            : DateTime.SpecifyKind(dto.StartDate.ToUniversalTime(), DateTimeKind.Utc);
        var endUtc = dto.EndDate.Kind == DateTimeKind.Utc
            ? dto.EndDate
            : DateTime.SpecifyKind(dto.EndDate.ToUniversalTime(), DateTimeKind.Utc);

        if (endUtc <= startUtc)
            return ServiceResult<RentDto>.Failure(ServiceErrorType.Validation, "EndDate must be after StartDate.");

        var hasOverlap = await _context.Rents.AnyAsync(r =>
            r.VehicleId == vehicle.Id &&
            (r.RentalStatus == RentalStatus.Pending ||
             r.RentalStatus == RentalStatus.Approved ||
             r.RentalStatus == RentalStatus.Active) &&
            r.StartDate < endUtc &&
            r.EndDate > startUtc);

        if (hasOverlap)
            return ServiceResult<RentDto>.Failure(ServiceErrorType.Conflict, "Vehicle already has an overlapping reservation for the selected dates.");

        var rentalDays = Math.Max(1, (int)Math.Ceiling((endUtc - startUtc).TotalDays));
        var totalPrice = rentalDays * vehicle.PricePerDay;

        var rent = new Rent
        {
            VehicleId = vehicle.Id,
            RentalAgencyId = vehicle.RentalAgencyId,
            RenterId = renter.Id,
            StartDate = startUtc,
            EndDate = endUtc,
            TotalPrice = totalPrice,
            RentalStatus = RentalStatus.Pending
        };

        await _context.Rents.AddAsync(rent);
        await _context.SaveChangesAsync();

        rent.Vehicle = vehicle;
        rent.RentalAgency = vehicle.RentalAgency;
        rent.Renter = renter;

        return ServiceResult<RentDto>.Success(MapToDto(rent));
    }

    public async Task<ServiceResult<RentDto>> UpdateStatusAsync(int id, UpdateRentStatusDto dto, UserContext actor)
    {
        var rent = await _context.Rents
            .Include(r => r.Vehicle)
            .Include(r => r.RentalAgency)
            .Include(r => r.Renter)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rent is null)
            return ServiceResult<RentDto>.Failure(ServiceErrorType.NotFound, $"Rent with ID {id} was not found.");

        if (actor.IsAgency && rent.RentalAgencyId != actor.RentalAgencyId)
            return ServiceResult<RentDto>.Failure(ServiceErrorType.Forbidden, "You can only update rental statuses for your own agency.");

        if (actor.IsRenter)
        {
            if (rent.RenterId != actor.RenterId)
                return ServiceResult<RentDto>.Failure(ServiceErrorType.Forbidden, "You can only update your own rentals.");

            if (dto.RentalStatus != RentalStatus.Cancelled)
                return ServiceResult<RentDto>.Failure(ServiceErrorType.Forbidden, "Renters can only cancel their own bookings.");
        }

        if (!IsValidTransition(rent.RentalStatus, dto.RentalStatus))
        {
            return ServiceResult<RentDto>.Failure(
                ServiceErrorType.Conflict,
                $"Invalid status transition from '{rent.RentalStatus}' to '{dto.RentalStatus}'.");
        }

        var previousStatus = rent.RentalStatus;
        rent.RentalStatus = dto.RentalStatus;

        if (rent.Vehicle is not null)
        {
            if (dto.RentalStatus == RentalStatus.Active)
            {
                rent.Vehicle.IsAvailable = false;
            }
            else if (previousStatus == RentalStatus.Active &&
                     (dto.RentalStatus == RentalStatus.Completed || dto.RentalStatus == RentalStatus.Cancelled))
            {
                var hasOtherActiveRent = await _context.Rents.AnyAsync(r =>
                    r.Id != rent.Id &&
                    r.VehicleId == rent.VehicleId &&
                    r.RentalStatus == RentalStatus.Active);

                if (!hasOtherActiveRent)
                    rent.Vehicle.IsAvailable = true;
            }
        }

        await _context.SaveChangesAsync();

        return ServiceResult<RentDto>.Success(MapToDto(rent));
    }

    public async Task<ServiceResult> DeleteAsync(int id, UserContext actor)
    {
        if (!actor.IsAdmin)
            return ServiceResult.Failure(ServiceErrorType.Forbidden, "Only Admins can delete rental records.");

        var rent = await _context.Rents.FindAsync(id);
        if (rent is null)
            return ServiceResult.Failure(ServiceErrorType.NotFound, $"Rent with ID {id} was not found.");

        if (rent.RentalStatus == RentalStatus.Active)
            return ServiceResult.Failure(ServiceErrorType.Conflict, "Cannot delete an active rental. Complete or cancel it first.");

        _context.Rents.Remove(rent);
        await _context.SaveChangesAsync();

        return ServiceResult.Success();
    }

    private static bool IsValidTransition(RentalStatus current, RentalStatus next)
    {
        if (current == next)
            return false;

        return current switch
        {
            RentalStatus.Pending => next is RentalStatus.Approved or RentalStatus.Cancelled,
            RentalStatus.Approved => next is RentalStatus.Active or RentalStatus.Cancelled,
            RentalStatus.Active => next is RentalStatus.Completed,
            RentalStatus.Completed => false,
            RentalStatus.Cancelled => false,
            _ => false
        };
    }

    private static RentDto MapToDto(Rent rent) => new()
    {
        Id = rent.Id,
        VehicleId = rent.VehicleId,
        VehicleLabel = rent.Vehicle is not null ? $"{rent.Vehicle.Brand} {rent.Vehicle.Model} ({rent.Vehicle.LicensePlate})" : null,
        RentalAgencyId = rent.RentalAgencyId,
        RentalAgencyName = rent.RentalAgency?.Name,
        RenterId = rent.RenterId,
        RenterName = rent.Renter is not null ? $"{rent.Renter.FirstName} {rent.Renter.LastName}" : null,
        StartDate = rent.StartDate,
        EndDate = rent.EndDate,
        TotalPrice = rent.TotalPrice,
        RentalStatus = rent.RentalStatus
    };
}
