using ECommerce.Web.DTOs;

namespace ECommerce.Web.Interfaces;

public interface IAdminUserService
{
    Task<List<AdminUserDto>> GetAllAsync();

    Task<AdminUserDetailsDto?> GetByPublicIdAsync(Guid publicId);

    Task UpdateRoleAsync(Guid publicId, UpdateUserRoleDto dto);

    Task DeleteAsync(Guid publicId);
}