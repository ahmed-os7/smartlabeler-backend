using Microsoft.AspNetCore.Identity;
using SmartLabeler.Core.Domain.Entities;
using SmartLabeler.Core.Domain.Interfaces;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Shared.DTOs.Auth;
using SmartLabeler.Shared.Helpers.JwtHelper;
using SmartLabeler.Shared.Responses.ApiResponses;
using System.Security.Claims;

namespace SmartLabeler.Core.Service.Implementations;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly JwtHelper _jwtHelper;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(
        UserManager<ApplicationUser> userManager, 
        SignInManager<ApplicationUser> signInManager, 
        JwtHelper jwtHelper,
        IEmailService emailService,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtHelper = jwtHelper;
        _emailService = emailService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<TokenResponseDto>> LoginAsync(LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.EmailOrUserName) 
                   ?? await _userManager.FindByNameAsync(loginDto.EmailOrUserName);

        if (user == null || !await _userManager.CheckPasswordAsync(user, loginDto.Password))
        {
            return ApiResponse<TokenResponseDto>.Fail("Invalid credentials");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _jwtHelper.GenerateToken(user.Id, user.UserName!, user.Email!, roles);
        var refreshToken = _jwtHelper.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return ApiResponse<TokenResponseDto>.Success(new TokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        }, "Login successful");
    }

    public async Task<ApiResponse<string>> RegisterAsync(RegisterDto registerDto)
    {
        var userExists = await _userManager.FindByEmailAsync(registerDto.Email);
        if (userExists != null) return ApiResponse<string>.Fail("Email already exists");

        var user = new ApplicationUser
        {
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            Email = registerDto.Email,
            UserName = registerDto.UserName,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);
        if (!result.Succeeded)
        {
            return ApiResponse<string>.Fail("Registration failed", result.Errors.Select(e => e.Description).ToList());
        }

        return ApiResponse<string>.Success(user.Id, "User registered successfully");
    }

    public async Task<ApiResponse<TokenResponseDto>> RefreshTokenAsync(TokenResponseDto tokenResponseDto)
    {
        var principal = _jwtHelper.GetPrincipalFromExpiredToken(tokenResponseDto.AccessToken);
        var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userId == null) return ApiResponse<TokenResponseDto>.Fail("Invalid token");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.RefreshToken != tokenResponseDto.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return ApiResponse<TokenResponseDto>.Fail("Invalid refresh token");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var newAccessToken = _jwtHelper.GenerateToken(user.Id, user.UserName!, user.Email!, roles);
        var newRefreshToken = _jwtHelper.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        await _userManager.UpdateAsync(user);

        return ApiResponse<TokenResponseDto>.Success(new TokenResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        });
    }

    public async Task<ApiResponse<string>> LogoutAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return ApiResponse<string>.Fail("User not found");

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _userManager.UpdateAsync(user);

        return ApiResponse<string>.Success(userId, "Logged out successfully");
    }

    public async Task<ApiResponse<string>> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return ApiResponse<string>.Fail("User not found");

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!result.Succeeded)
        {
            return ApiResponse<string>.Fail("Change password failed", result.Errors.Select(e => e.Description).ToList());
        }

        return ApiResponse<string>.Success(userId, "Password changed successfully");
    }

    public async Task<ApiResponse<bool>> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        
        // Don't reveal if user exists or not
        if (user != null)
        {
            var otpCode = new Random().Next(100000, 999999).ToString();
            
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var hashedOtp = Convert.ToBase64String(sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(otpCode)));

            var otpEntity = new PasswordResetOtp
            {
                Email = dto.Email,
                OtpCode = hashedOtp,
                ExpirationTime = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false,
                FailedAttempts = 0,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<PasswordResetOtp>().AddAsync(otpEntity);
            await _unitOfWork.SaveChangesAsync();

            var subject = "SmartLabeler Password Reset Code";
            var body = $@"
            Hello {user.FirstName ?? user.UserName},<br><br>
            Your OTP code is:<br>
            <b>{otpCode}</b><br><br>
            This code will expire in 10 minutes.";

            await _emailService.SendEmailAsync(user.Email!, subject, body);
        }

        return ApiResponse<bool>.Success(true, "If the email is registered, an OTP will be sent.");
    }

    public async Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var otpRecords = await _unitOfWork.Repository<PasswordResetOtp>()
            .FindAsync(x => x.Email == dto.Email && !x.IsUsed);

        var validOtp = otpRecords.OrderByDescending(x => x.CreatedAt).FirstOrDefault();

        if (validOtp == null)
        {
            return ApiResponse<bool>.Fail("Invalid OTP request.");
        }

        if (validOtp.FailedAttempts >= 3)
        {
            validOtp.IsUsed = true;
            _unitOfWork.Repository<PasswordResetOtp>().Update(validOtp);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<bool>.Fail("Maximum attempts reached. Please request a new OTP.");
        }

        if (validOtp.ExpirationTime < DateTime.UtcNow)
        {
            return ApiResponse<bool>.Fail("OTP has expired.");
        }

        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var hashedInputOtp = Convert.ToBase64String(sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(dto.Otp)));

        if (validOtp.OtpCode != hashedInputOtp)
        {
            validOtp.FailedAttempts++;
            _unitOfWork.Repository<PasswordResetOtp>().Update(validOtp);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<bool>.Fail("Invalid OTP.");
        }

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return ApiResponse<bool>.Fail("User not found.");
        }

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, resetToken, dto.NewPassword);

        if (!result.Succeeded)
        {
            return ApiResponse<bool>.Fail("Failed to reset password.", result.Errors.Select(e => e.Description).ToList());
        }

        validOtp.IsUsed = true;
        _unitOfWork.Repository<PasswordResetOtp>().Update(validOtp);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Success(true, "Password reset successfully.");
    }
}

