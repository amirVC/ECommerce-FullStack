using ECommerceAPI.DTOs;

namespace ECommerceAPI.Services.Interfaces;

public interface IAdminReviewService
{
    Task<PagedResultDto<AdminReviewDto>> GetAllReviewsAsync(
        int page, int pageSize, string? status);

    Task<AdminReviewDto> UpdateStatusAsync(Guid publicId, string status);

    Task DeleteReviewAsync(Guid publicId);
}