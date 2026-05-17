using SmartLabeler.Shared.DTOs.Users;
using SmartLabeler.Shared.Responses.ApiResponses;

namespace SmartLabeler.Core.Service.Abstraction.Interfaces;

public interface IUserService
{
    Task<ApiResponse<IEnumerable<UserResponseDto>>> GetUsersAsync();
    Task<ApiResponse<UserResponseDto>> GetUserByIdAsync(string id);
    Task<ApiResponse<UserResponseDto>> GetCurrentUserAsync(string userId);
    Task<ApiResponse<string>> UpdateUserAsync(string id, UserResponseDto userDto);
    Task<ApiResponse<string>> DeleteUserAsync(string id);
}
