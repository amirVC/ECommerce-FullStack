using ECommerceAPI.DTOs;
using ECommerceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Controllers.Admin;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Roles = "Admin")]
public class CampaignsController : ControllerBase
{
    private readonly ICampaignService _campaignService;

    public CampaignsController(ICampaignService campaignService)
    {
        _campaignService = campaignService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var campaigns = await _campaignService.GetAllAsync();

        return Ok(campaigns);
    }
[HttpGet("{publicId:guid}")]
public async Task<IActionResult> GetByPublicId(Guid publicId)
{
    var campaign = await _campaignService.GetByPublicIdAsync(publicId);

    if (campaign == null)
        return NotFound(new { Message = "Campaign not found." });

    return Ok(campaign);
}

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] AdminCreateCampaignDto dto)
    {
        var campaign = await _campaignService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetByPublicId),
            new { publicId = campaign.PublicId },
            campaign);
    }

[HttpPut("{publicId:guid}")]
public async Task<IActionResult> Update(
    Guid publicId,
    [FromBody] AdminUpdateCampaignDto dto)
{
    var campaign = await _campaignService.UpdateByPublicIdAsync(publicId, dto);

    if (campaign == null)
        return NotFound(new { Message = "Campaign not found." });

    return Ok(campaign);
}

[HttpDelete("{publicId:guid}")]
public async Task<IActionResult> Delete(Guid publicId)
{
    var deleted = await _campaignService.DeleteByPublicIdAsync(publicId);

    if (!deleted)
        return NotFound(new { Message = "Campaign not found." });

    return Ok(new
    {
        Message = "Campaign deleted successfully."
    });
}
}