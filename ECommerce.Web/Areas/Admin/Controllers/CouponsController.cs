using ECommerce.Web.DTOs;
using ECommerce.Web.Interfaces;
using ECommerce.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CouponsController : Controller
{
    private readonly IAdminCouponService _couponService;
    private readonly ICategoryService _categoryService;
    private readonly IAdminProductService _productService;

    public CouponsController(
        IAdminCouponService couponService,
        ICategoryService categoryService,
        IAdminProductService productService)
    {
        _couponService = couponService;
        _categoryService = categoryService;
        _productService = productService;
    }

    public async Task<IActionResult> Index(int page = 1)
    {
        var result = await _couponService.GetAllAsync(page, 20);

        ViewBag.CurrentPage = result.CurrentPage;
        ViewBag.TotalPages = result.TotalPages;

        return View(result.Items);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new AdminCreateCouponViewModel
        {
            Categories = await _categoryService.GetAllAsync(),
            Products = await _productService.GetAllAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminCreateCouponViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await _categoryService.GetAllAsync();
            model.Products = await _productService.GetAllAsync();

            return View(model);
        }

        try
        {
            await _couponService.CreateAsync(model.Coupon);

            TempData["SuccessMessage"] = "Coupon created successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            model.Categories = await _categoryService.GetAllAsync();
            model.Products = await _productService.GetAllAsync();

            return View(model);
        }
    }

    // GET: /Admin/Coupons/Edit/{publicId}
    [HttpGet("Admin/Coupons/Edit/{publicId:guid}")]
    public async Task<IActionResult> Edit(Guid publicId)
    {
        if (publicId == Guid.Empty)
            return NotFound();

        var coupon = await _couponService.GetByPublicIdAsync(publicId);

        if (coupon == null)
            return NotFound();

        var model = new AdminEditCouponViewModel
        {
            Id = coupon.Id,
            PublicId = coupon.PublicId,
            Code = coupon.Code,
            TimesUsed = coupon.TimesUsed,

            Coupon = new AdminUpdateCouponDto
            {
                Description = coupon.Description,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                MaxDiscountAmount = coupon.MaxDiscountAmount,
                Scope = coupon.Scope,
                MinimumOrderAmount = coupon.MinimumOrderAmount,
                UsageLimitTotal = coupon.UsageLimitTotal,
                UsageLimitPerUser = coupon.UsageLimitPerUser,
                StartDate = coupon.StartDate,
                EndDate = coupon.EndDate,
                IsActive = coupon.IsActive,
                ProductIds = coupon.ProductIds,
                CategoryIds = coupon.CategoryIds
            },

            Categories = await _categoryService.GetAllAsync(),
            Products = await _productService.GetAllAsync()
        };

        return View(model);
    }

    // POST: /Admin/Coupons/Edit/{publicId}
    [HttpPost("Admin/Coupons/Edit/{publicId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        Guid publicId,
        AdminEditCouponViewModel model)
    {
        if (publicId == Guid.Empty)
            return NotFound();

        if (!ModelState.IsValid)
        {
            model.PublicId = publicId;
            model.Categories = await _categoryService.GetAllAsync();
            model.Products = await _productService.GetAllAsync();

            return View(model);
        }

        try
        {
            var updated = await _couponService.UpdateByPublicIdAsync(
                publicId,
                model.Coupon);

            if (updated == null)
                return NotFound();

            TempData["SuccessMessage"] = "Coupon updated successfully.";

            return RedirectToAction(
                nameof(Edit),
                new { publicId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            model.PublicId = publicId;
            model.Categories = await _categoryService.GetAllAsync();
            model.Products = await _productService.GetAllAsync();

            return View(model);
        }
    }
[HttpPost("Admin/Coupons/Delete/{publicId:guid}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Delete(Guid publicId)
{
    await _couponService.DeleteByPublicIdAsync(publicId);

    return RedirectToAction(nameof(Index));
}
}