
using ECommerce.Web.DTOs;
using ECommerce.Web.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class CampaignsController : Controller
{
    private readonly IAdminCampaignService _campaignService;
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public CampaignsController(
        IAdminCampaignService campaignService,
        IProductService productService,
        ICategoryService categoryService)
    {
        _campaignService = campaignService;
        _productService = productService;
        _categoryService = categoryService;
    }

    // INDEX

    public async Task<IActionResult> Index()
    {
        var campaigns = await _campaignService.GetAllAsync();

        return View(campaigns);
    }

    // CREATE - GET

    public async Task<IActionResult> Create()
    {
        await LoadCampaignViewDataAsync();

        return View();
    }

    // CREATE - POST

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        AdminCreateCampaignDto dto)
    {
        if (!ModelState.IsValid)
        {
            await LoadCampaignViewDataAsync();

            return View(dto);
        }

        try
        {
            await _campaignService.CreateAsync(dto);

            TempData["Success"] =
                "Campaign created successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;

            await LoadCampaignViewDataAsync();

            return View(dto);
        }
    }

    // EDIT - GET
    // The route value "id" is a GUID (Campaign.PublicId),
    // not the numeric database primary key.

    public async Task<IActionResult> Edit(Guid id)
    {
        if (id == Guid.Empty)
            return NotFound();

        var campaign =
            await _campaignService.GetByPublicIdAsync(id);

        if (campaign == null)
            return NotFound();

        await LoadCampaignViewDataAsync();

        return View(campaign);
    }

    // EDIT - POST

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        Guid id,
        AdminUpdateCampaignDto dto)
    {
        if (id == Guid.Empty)
            return NotFound();

        if (!ModelState.IsValid)
        {
            await LoadCampaignViewDataAsync();

            var campaign = BuildCampaignViewModel(id, dto);

            return View(campaign);
        }

        try
        {
            var result =
                await _campaignService.UpdateByPublicIdAsync(id, dto);

            if (result == null)
                return NotFound();

            TempData["SuccessMessage"] =
                "Campaign updated successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;

            await LoadCampaignViewDataAsync();

            var campaign = BuildCampaignViewModel(id, dto);

            return View(campaign);
        }
    }

    // DELETE - POST

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (id == Guid.Empty)
            return NotFound();

        try
        {
            await _campaignService.DeleteByPublicIdAsync(id);

            TempData["SuccessMessage"] =
                "Campaign deleted successfully.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // LOAD PRODUCTS AND CATEGORIES

    private async Task LoadCampaignViewDataAsync()
    {
        var products = await _productService.GetProductsAsync();
        var categories = await _categoryService.GetAllAsync();

        ViewBag.Products = products.Items;
        ViewBag.Categories = categories;
    }

    // BUILD EDIT VIEW MODEL

    private static CampaignDto BuildCampaignViewModel(
        Guid publicId,
        AdminUpdateCampaignDto dto)
    {
        return new CampaignDto
        {
            PublicId = publicId,

            Name = dto.Name,
            Description = dto.Description,

            DiscountType = dto.DiscountType,
            DiscountValue = dto.DiscountValue,

            StartDate = dto.StartDate,
            EndDate = dto.EndDate,

            IsActive = dto.IsActive,

            ProductIds = dto.ProductIds ?? new List<int>(),
            CategoryIds = dto.CategoryIds ?? new List<int>()
        };
    }
}
