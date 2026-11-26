using ECommerceAPI.DTOs;
using ECommerceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ReviewsController : ControllerBase
    {
        private readonly IAdminReviewService _adminReviewService;

        public ReviewsController(IAdminReviewService adminReviewService)
        {
            _adminReviewService = adminReviewService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? status = null)
        {
            return Ok(await _adminReviewService.GetAllReviewsAsync(page, pageSize, status));
        }

        [HttpPost("{publicId:guid}/status")]
        public async Task<IActionResult> UpdateStatus(
            Guid publicId,
            [FromBody] AdminUpdateReviewStatusDto dto)
        {
            return Ok(await _adminReviewService.UpdateStatusAsync(publicId, dto.Status));
        }

        [HttpDelete("{publicId:guid}")]
        public async Task<IActionResult> Delete(Guid publicId)
        {
            await _adminReviewService.DeleteReviewAsync(publicId);

            return NoContent();
        }
    }
}