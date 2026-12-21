using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services.Interfaces;

public interface IAdminCategoryService
{
    Task<IEnumerable<AdminCategoryResponseDto>> GetAllAsync();

    Task<AdminCategoryResponseDto> CreateAsync(
        AdminCreateCategoryDto dto);

    Task<AdminCategoryResponseDto?> GetBySlugAsync(
        string slug);

    Task<AdminCategoryResponseDto?> UpdateAsync(
        string slug,
        AdminUpdateCategoryDto dto);

    Task DeleteIconAsync(string slug);

    Task DeleteAsync(int id);
}