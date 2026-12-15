using CarRentalManagementApi.DTOs.Vehicles;
using CarRentalManagementApi.Services.Common;

namespace CarRentalManagementApi.Services.VehicleServices;

public interface IVehicleService
{
    Task<ServiceResult<IReadOnlyList<VehicleDto>>> GetAllAsync(VehicleFilterDto filter);
    Task<ServiceResult<IReadOnlyList<VehicleDto>>> GetAvailableAsync();
    Task<ServiceResult<VehicleDto>> GetByIdAsync(int id);
    Task<ServiceResult<VehicleDto>> CreateAsync(CreateVehicleDto dto, UserContext actor);
    Task<ServiceResult<VehicleDto>> UpdateAsync(int id, UpdateVehicleDto dto, UserContext actor);
    Task<ServiceResult> DeleteAsync(int id, UserContext actor);
}
