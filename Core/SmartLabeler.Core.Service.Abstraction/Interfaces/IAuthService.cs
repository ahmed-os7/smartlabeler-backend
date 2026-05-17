using SmartLabeler.Shared.DTOs.Auth;
using SmartLabeler.Shared.Responses.ApiResponses;

namespace SmartLabeler.Core.Service.Abstraction.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<TokenResponseDto>> LoginAsync(LoginDto loginDto);
    Task<ApiResponse<string>> RegisterAsync(RegisterDto registerDto);
    Task<ApiResponse<TokenResponseDto>> RefreshTokenAsync(TokenResponseDto tokenResponseDto);
    Task<ApiResponse<string>> LogoutAsync(string userId);
    Task<ApiResponse<string>> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    Task<ApiResponse<bool>> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto dto);
}
