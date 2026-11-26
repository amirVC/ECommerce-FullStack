using ECommerce.Web.DTOs;

namespace ECommerce.Web.Interfaces;

public interface IAdminReviewService
{
    Task<PagedResultDto<AdminReviewDto>> GetAllReviewsAsync(
        int page, int pageSize, string? status);

    Task UpdateStatusAsync(Guid publicId, string status);

    Task DeleteReviewAsync(Guid publicId);
}