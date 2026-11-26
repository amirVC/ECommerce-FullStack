using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services.Interfaces;

public interface IAdminUserService
{
    Task<List<AdminUserDto>> GetAllAsync();

    Task<AdminUserDetailsDto?> GetByPublicIdAsync(Guid publicId);

    Task UpdateRoleAsync(Guid publicId, UpdateUserRoleDto dto);

    Task DeleteAsync(Guid publicId);
}