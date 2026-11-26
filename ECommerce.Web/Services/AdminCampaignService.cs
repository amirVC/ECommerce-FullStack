
using ECommerce.Web.DTOs;
using ECommerce.Web.Interfaces;
using ECommerce.Web.Services.Http;

namespace ECommerce.Web.Services;

public class AdminCampaignService : IAdminCampaignService
{
    private readonly IApiClient _apiClient;

    public AdminCampaignService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<List<CampaignDto>> GetAllAsync()
    {
        return await _apiClient.GetAsync<List<CampaignDto>>(
            "api/admin/campaigns")
            ?? new List<CampaignDto>();
    }

    public async Task<CampaignDto?> GetByPublicIdAsync(Guid publicId)
    {
        if (publicId == Guid.Empty)
            return null;

        return await _apiClient.GetAsync<CampaignDto>(
            $"api/admin/campaigns/{publicId}");
    }

    public async Task<CampaignDto> CreateAsync(
        AdminCreateCampaignDto dto)
    {
        dto.StartDate = ToUtc(dto.StartDate);
        dto.EndDate = ToUtc(dto.EndDate);

        return await _apiClient.PostAsync<
            AdminCreateCampaignDto,
            CampaignDto>(
            "api/admin/campaigns",
            dto);
    }

    public async Task<CampaignDto?> UpdateByPublicIdAsync(
        Guid publicId,
        AdminUpdateCampaignDto dto)
    {
        if (publicId == Guid.Empty)
            return null;

        dto.StartDate = ToUtc(dto.StartDate);
        dto.EndDate = ToUtc(dto.EndDate);

        return await _apiClient.PutAsync<
            AdminUpdateCampaignDto,
            CampaignDto>(
            $"api/admin/campaigns/{publicId}",
            dto);
    }

    public async Task DeleteByPublicIdAsync(Guid publicId)
    {
        if (publicId == Guid.Empty)
            throw new ArgumentException("Invalid campaign PublicId.");

        await _apiClient.DeleteAsync<object>(
            $"api/admin/campaigns/{publicId}");
    }

    private static DateTime ToUtc(DateTime value)
    {
        return DateTime.SpecifyKind(
            value,
            DateTimeKind.Local
        ).ToUniversalTime();
    }
}
