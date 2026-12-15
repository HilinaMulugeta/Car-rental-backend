using CarRentalManagementApi.DTOs.RentalAgencies;
using CarRentalManagementApi.Services.Common;

namespace CarRentalManagementApi.Services.RentalAgencyServices;

public interface IRentalAgencyService
{
    Task<ServiceResult<IReadOnlyList<RentalAgencyDto>>> GetAllAsync();
    Task<ServiceResult<RentalAgencyDto>> GetByIdAsync(int id);
    Task<ServiceResult<RentalAgencyDto>> CreateAsync(CreateRentalAgencyDto dto, UserContext actor);
    Task<ServiceResult<RentalAgencyDto>> UpdateAsync(int id, UpdateRentalAgencyDto dto, UserContext actor);
    Task<ServiceResult> DeleteAsync(int id, UserContext actor);
}
