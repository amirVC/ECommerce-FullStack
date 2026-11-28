using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Controllers.Admin;

[ApiController]
[Route("api/admin/coupons")]
[Authorize(Roles = "Admin")]
public class CouponsController : ControllerBase
{
    private readonly ICouponService _couponService;
    private readonly IAuditLogService _auditLogService;

    public CouponsController(
        ICouponService couponService,
        IAuditLogService auditLogService)
    {
        _couponService = couponService;
        _auditLogService = auditLogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return Ok(await _couponService.GetAllAsync(page, pageSize));
    }

    // GET: api/admin/coupons/{publicId}
    [HttpGet("{publicId:guid}")]
    public async Task<IActionResult> GetByPublicId(Guid publicId)
    {
        var coupon = await _couponService.GetByPublicIdAsync(publicId);

        return coupon is null
            ? NotFound("Coupon not found.")
            : Ok(coupon);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] AdminCreateCouponDto dto)
    {
        var created = await _couponService.CreateAsync(dto);

        await _auditLogService.LogAsync(
            action: "CouponCreated",
            severity: AuditSeverity.Info,
            entityType: "Coupon",
            entityPublicId: created.PublicId,
            message: $"Coupon \"{created.Code}\" created.",
            newValues: created);

        return CreatedAtAction(
            nameof(GetByPublicId),
            new { publicId = created.PublicId },
            created);
    }

    // PUT: api/admin/coupons/{publicId}
    [HttpPut("{publicId:guid}")]
    public async Task<IActionResult> Update(
        Guid publicId,
        [FromBody] AdminUpdateCouponDto dto)
    {
        // Snapshot before the update so the log can show old vs new values.
        var before = await _couponService.GetByPublicIdAsync(publicId);

        var updated = await _couponService.UpdateByPublicIdAsync(publicId, dto);

        if (updated is null)
            return NotFound("Coupon not found.");

        await _auditLogService.LogAsync(
            action: "CouponUpdated",
            severity: AuditSeverity.Info,
            entityType: "Coupon",
            entityPublicId: publicId,
            message: $"Coupon \"{updated.Code}\" updated.",
            oldValues: before,
            newValues: updated);

        return Ok(updated);
    }

    // DELETE: api/admin/coupons/{publicId}
    [HttpDelete("{publicId:guid}")]
    public async Task<IActionResult> Delete(Guid publicId)
    {
        var before = await _couponService.GetByPublicIdAsync(publicId);

        var deleted = await _couponService.DeleteByPublicIdAsync(publicId);

        if (!deleted)
            return NotFound("Coupon not found.");

        await _auditLogService.LogAsync(
            action: "CouponDeleted",
            severity: AuditSeverity.Warning,
            entityType: "Coupon",
            entityPublicId: publicId,
            message: before is null
                ? "Coupon deleted."
                : $"Coupon \"{before.Code}\" deleted.",
            oldValues: before);

        return NoContent();
    }
}