using ECommerce.Web.Common;
using ECommerce.Web.DTOs;

namespace ECommerce.Web.Interfaces;

public interface IAdminCouponService
{
    Task<PagedResultDto<CouponDto>> GetAllAsync(int page, int pageSize);

    Task<CouponDto> CreateAsync(AdminCreateCouponDto dto);

    Task<CouponDto?> GetByPublicIdAsync(Guid publicId);

    Task<CouponDto?> UpdateByPublicIdAsync(
        Guid publicId,
        AdminUpdateCouponDto dto);

    Task DeleteByPublicIdAsync(Guid publicId);
}