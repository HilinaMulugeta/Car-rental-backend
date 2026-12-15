using CarRentalManagementApi.DTOs.Auth;
using CarRentalManagementApi.Services.Common;

namespace CarRentalManagementApi.Services.AuthServices;

public interface IAuthService
{
    Task<ServiceResult<AuthResponseDto>> RegisterRenterAsync(RegisterRenterRequestDto dto);
    Task<ServiceResult<UserDto>> RegisterAgencyAsync(RegisterAgencyRequestDto dto);
    Task<ServiceResult<UserDto>> RegisterAdminAsync(RegisterAdminRequestDto dto);
    Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginRequestDto dto);
    Task<ServiceResult<IReadOnlyList<UserDto>>> GetAllUsersAsync();
    Task<ServiceResult<UserDto>> GetCurrentUserAsync(int userId);
}
