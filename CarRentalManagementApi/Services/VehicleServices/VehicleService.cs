using CarRentalManagementApi.Data;
using CarRentalManagementApi.DTOs.Vehicles;
using CarRentalManagementApi.Models;
using CarRentalManagementApi.Services.Common;
using Microsoft.EntityFrameworkCore;

namespace CarRentalManagementApi.Services.VehicleServices;

public class VehicleService : IVehicleService
{
    private readonly CarRentalDbContext _context;

    public VehicleService(CarRentalDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<IReadOnlyList<VehicleDto>>> GetAllAsync(VehicleFilterDto filter)
    {
        if (filter.MinPrice.HasValue && filter.MaxPrice.HasValue && filter.MinPrice > filter.MaxPrice)
        {
            return ServiceResult<IReadOnlyList<VehicleDto>>.Failure(
                ServiceErrorType.Validation,
                "MinPrice cannot be greater than MaxPrice.");
        }

        var query = _context.Vehicles
            .AsNoTracking()
            .Include(v => v.RentalAgency)
            .AsQueryable();

        if (filter.IsAvailable.HasValue)
            query = query.Where(v => v.IsAvailable == filter.IsAvailable.Value);

        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            var brand = filter.Brand.Trim().ToLower();
            query = query.Where(v => v.Brand.ToLower().Contains(brand));
        }

        if (!string.IsNullOrWhiteSpace(filter.Model))
        {
            var model = filter.Model.Trim().ToLower();
            query = query.Where(v => v.Model.ToLower().Contains(model));
        }

        if (filter.RentalAgencyId.HasValue)
            query = query.Where(v => v.RentalAgencyId == filter.RentalAgencyId.Value);

        if (filter.MinPrice.HasValue)
            query = query.Where(v => v.PricePerDay >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(v => v.PricePerDay <= filter.MaxPrice.Value);

        var vehicles = await query
            .OrderBy(v => v.Id)
            .Select(v => MapToDto(v))
            .ToListAsync();

        return ServiceResult<IReadOnlyList<VehicleDto>>.Success(vehicles);
    }

    public async Task<ServiceResult<IReadOnlyList<VehicleDto>>> GetAvailableAsync()
    {
        return await GetAllAsync(new VehicleFilterDto { IsAvailable = true });
    }

    public async Task<ServiceResult<VehicleDto>> GetByIdAsync(int id)
    {
        var vehicle = await _context.Vehicles
            .AsNoTracking()
            .Include(v => v.RentalAgency)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vehicle is null)
            return ServiceResult<VehicleDto>.Failure(ServiceErrorType.NotFound, $"Vehicle with ID {id} was not found.");

        return ServiceResult<VehicleDto>.Success(MapToDto(vehicle));
    }

    public async Task<ServiceResult<VehicleDto>> CreateAsync(CreateVehicleDto dto, UserContext actor)
    {
        if (!actor.IsAdmin && !actor.IsAgency)
            return ServiceResult<VehicleDto>.Failure(ServiceErrorType.Forbidden, "Only Admin or Agency users can add vehicles.");

        if (actor.IsAgency && actor.RentalAgencyId != dto.RentalAgencyId)
            return ServiceResult<VehicleDto>.Failure(ServiceErrorType.Forbidden, "Agencies can only add vehicles for their own RentalAgencyId.");

        var agency = await _context.RentalAgencies.FindAsync(dto.RentalAgencyId);
        if (agency is null)
            return ServiceResult<VehicleDto>.Failure(ServiceErrorType.NotFound, $"RentalAgency with ID {dto.RentalAgencyId} was not found.");

        var normalizedPlate = dto.LicensePlate.Trim().ToUpperInvariant();
        if (await _context.Vehicles.AnyAsync(v => v.LicensePlate.ToUpper() == normalizedPlate))
            return ServiceResult<VehicleDto>.Failure(ServiceErrorType.Conflict, $"A vehicle with license plate '{normalizedPlate}' already exists.");

        var vehicle = new Vehicle
        {
            Brand = dto.Brand.Trim(),
            Model = dto.Model.Trim(),
            Year = dto.Year,
            LicensePlate = normalizedPlate,
            Color = dto.Color.Trim(),
            PricePerDay = dto.PricePerDay,
            IsAvailable = dto.IsAvailable,
            RentalAgencyId = dto.RentalAgencyId
        };

        await _context.Vehicles.AddAsync(vehicle);
        await _context.SaveChangesAsync();

        vehicle.RentalAgency = agency;
        return ServiceResult<VehicleDto>.Success(MapToDto(vehicle));
    }

    public async Task<ServiceResult<VehicleDto>> UpdateAsync(int id, UpdateVehicleDto dto, UserContext actor)
    {
        if (!actor.IsAdmin && !actor.IsAgency)
            return ServiceResult<VehicleDto>.Failure(ServiceErrorType.Forbidden, "Only Admin or Agency users can update vehicles.");

        var vehicle = await _context.Vehicles
            .Include(v => v.RentalAgency)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vehicle is null)
            return ServiceResult<VehicleDto>.Failure(ServiceErrorType.NotFound, $"Vehicle with ID {id} was not found.");

        if (actor.IsAgency && actor.RentalAgencyId != vehicle.RentalAgencyId)
            return ServiceResult<VehicleDto>.Failure(ServiceErrorType.Forbidden, "You can only update vehicles belonging to your own agency.");

        var normalizedPlate = dto.LicensePlate.Trim().ToUpperInvariant();
        if (await _context.Vehicles.AnyAsync(v => v.Id != id && v.LicensePlate.ToUpper() == normalizedPlate))
            return ServiceResult<VehicleDto>.Failure(ServiceErrorType.Conflict, $"A vehicle with license plate '{normalizedPlate}' already exists.");

        vehicle.Brand = dto.Brand.Trim();
        vehicle.Model = dto.Model.Trim();
        vehicle.Year = dto.Year;
        vehicle.LicensePlate = normalizedPlate;
        vehicle.Color = dto.Color.Trim();
        vehicle.PricePerDay = dto.PricePerDay;
        vehicle.IsAvailable = dto.IsAvailable;

        await _context.SaveChangesAsync();

        return ServiceResult<VehicleDto>.Success(MapToDto(vehicle));
    }

    public async Task<ServiceResult> DeleteAsync(int id, UserContext actor)
    {
        if (!actor.IsAdmin && !actor.IsAgency)
            return ServiceResult.Failure(ServiceErrorType.Forbidden, "Only Admin or Agency users can delete vehicles.");

        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle is null)
            return ServiceResult.Failure(ServiceErrorType.NotFound, $"Vehicle with ID {id} was not found.");

        if (actor.IsAgency && actor.RentalAgencyId != vehicle.RentalAgencyId)
            return ServiceResult.Failure(ServiceErrorType.Forbidden, "You can only delete vehicles belonging to your own agency.");

        if (await _context.Rents.AnyAsync(r => r.VehicleId == id))
            return ServiceResult.Failure(ServiceErrorType.Conflict, "Cannot delete a vehicle that has existing rental records.");

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync();

        return ServiceResult.Success();
    }

    private static VehicleDto MapToDto(Vehicle vehicle) => new()
    {
        Id = vehicle.Id,
        Brand = vehicle.Brand,
        Model = vehicle.Model,
        Year = vehicle.Year,
        LicensePlate = vehicle.LicensePlate,
        Color = vehicle.Color,
        PricePerDay = vehicle.PricePerDay,
        IsAvailable = vehicle.IsAvailable,
        RentalAgencyId = vehicle.RentalAgencyId,
        RentalAgencyName = vehicle.RentalAgency?.Name
    };
}
