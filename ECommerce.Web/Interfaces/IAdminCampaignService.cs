
using ECommerce.Web.DTOs;

namespace ECommerce.Web.Interfaces;

public interface IAdminCampaignService
{
    Task<List<CampaignDto>> GetAllAsync();

    Task<CampaignDto?> GetByPublicIdAsync(Guid publicId);

    Task<CampaignDto> CreateAsync(AdminCreateCampaignDto dto);

    Task<CampaignDto?> UpdateByPublicIdAsync(
        Guid publicId,
        AdminUpdateCampaignDto dto);

    Task DeleteByPublicIdAsync(Guid publicId);
}
