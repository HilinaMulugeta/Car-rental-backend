using CarRentalManagementApi.DTOs.Rents;
using CarRentalManagementApi.Services.Common;

namespace CarRentalManagementApi.Services.RentServices;

public interface IRentService
{
    Task<ServiceResult<IReadOnlyList<RentDto>>> GetAllAsync(UserContext actor);
    Task<ServiceResult<RentDto>> GetByIdAsync(int id, UserContext actor);
    Task<ServiceResult<RentDto>> CreateAsync(CreateRentDto dto, UserContext actor);
    Task<ServiceResult<RentDto>> UpdateStatusAsync(int id, UpdateRentStatusDto dto, UserContext actor);
    Task<ServiceResult> DeleteAsync(int id, UserContext actor);
}
