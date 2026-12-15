using CarRentalManagementApi.DTOs.Renters;
using CarRentalManagementApi.Services.Common;

namespace CarRentalManagementApi.Services.RenterServices;

public interface IRenterService
{
    Task<ServiceResult<IReadOnlyList<RenterDto>>> GetAllAsync(UserContext actor);
    Task<ServiceResult<RenterDto>> GetByIdAsync(int id, UserContext actor);
    Task<ServiceResult<RenterDto>> CreateAsync(CreateRenterDto dto, UserContext actor);
    Task<ServiceResult<RenterDto>> UpdateAsync(int id, UpdateRenterDto dto, UserContext actor);
    Task<ServiceResult> DeleteAsync(int id, UserContext actor);
}
