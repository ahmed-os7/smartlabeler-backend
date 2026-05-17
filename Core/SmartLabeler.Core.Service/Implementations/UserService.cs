using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartLabeler.Core.Domain.Entities;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Shared.DTOs.Users;
using SmartLabeler.Shared.Responses.ApiResponses;

namespace SmartLabeler.Core.Service.Implementations;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<ApiResponse<IEnumerable<UserResponseDto>>> GetUsersAsync()
    {
        var users = await _userManager.Users.ToListAsync();
        var userDtos = users.Select(u => new UserResponseDto
        {
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email!,
            UserName = u.UserName!
        });

        return ApiResponse<IEnumerable<UserResponseDto>>.Success(userDtos, "Users retrieved successfully.");
    }

    public async Task<ApiResponse<UserResponseDto>> GetUserByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return ApiResponse<UserResponseDto>.Fail("User not found");

        var userDto = new UserResponseDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email!,
            UserName = user.UserName!
        };

        return ApiResponse<UserResponseDto>.Success(userDto, "User profile retrieved successfully.");
    }

    public async Task<ApiResponse<UserResponseDto>> GetCurrentUserAsync(string userId)
    {
        return await GetUserByIdAsync(userId);
    }

    public async Task<ApiResponse<string>> UpdateUserAsync(string id, UserResponseDto userDto)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return ApiResponse<string>.Fail("User not found");

        user.FirstName = userDto.FirstName;
        user.LastName = userDto.LastName;
        user.Email = userDto.Email;
        user.UserName = userDto.UserName;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return ApiResponse<string>.Fail("Update failed", result.Errors.Select(e => e.Description).ToList());
        }

        return ApiResponse<string>.Success(id, "User updated successfully");
    }

    public async Task<ApiResponse<string>> DeleteUserAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return ApiResponse<string>.Fail("User not found");

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            return ApiResponse<string>.Fail("Delete failed", result.Errors.Select(e => e.Description).ToList());
        }

        return ApiResponse<string>.Success(id, "User deleted successfully");
    }
}
