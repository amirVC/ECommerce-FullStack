using ECommerceAPI.DTOs;
using ECommerceAPI.Models;

namespace ECommerceAPI.Services.Interfaces;

public interface ICouponService
{
    Task<PagedResultDto<CouponDto>> GetAllAsync(int page, int pageSize);

    Task<CouponDto> CreateAsync(AdminCreateCouponDto dto);

    Task<CouponDto?> GetByPublicIdAsync(Guid publicId);

    Task<CouponDto?> UpdateByPublicIdAsync(
        Guid publicId,
        AdminUpdateCouponDto dto);

    Task<bool> DeleteByPublicIdAsync(Guid publicId);

    Task<CouponValidationResultDto> ValidateAsync(
        string code,
        int userId,
        Cart cart);

    Task RecordUsageAsync(
        string code,
        int userId,
        int orderId,
        decimal discountApplied);
}