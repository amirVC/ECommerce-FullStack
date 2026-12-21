using ECommerce.Web.DTOs;
using ECommerce.Web.Interfaces;
using ECommerce.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class CategoriesController : Controller
{
    private readonly IAdminCategoryService _categoryService;

    public CategoriesController(
        IAdminCategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    // GET: /Admin/Categories
    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllAsync();

        categories = categories
            .OrderByDescending(c => c.Id)
            .ToList();

        return View(categories);
    }

    // GET: /Admin/Categories/Create
    public IActionResult Create()
    {
        return View(new AdminCreateCategoryViewModel());
    }

    // POST: /Admin/Categories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        AdminCreateCategoryViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _categoryService.CreateAsync(model.Category);

        return RedirectToAction(nameof(Index));
    }

    // GET: /Admin/Categories/Edit/{slug}
    [HttpGet("Edit/{slug}")]
    public async Task<IActionResult> Edit(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return BadRequest();

        var category = await _categoryService.GetBySlugAsync(slug);

        if (category == null)
            return NotFound();

        var model = new AdminEditCategoryViewModel
        {
            Id = category.Id,

            Category = new AdminUpdateCategoryDto
            {
                Name = category.Name,
                Slug = category.Slug,
                IconImageUrl = category.IconImageUrl
            }
        };

        ViewBag.Slug = category.Slug;

        return View(model);
    }

    // POST: /Admin/Categories/Edit/{slug}
    [HttpPost("Edit/{slug}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        string slug,
        AdminEditCategoryViewModel model)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return BadRequest();

        if (!ModelState.IsValid)
        {
            ViewBag.Slug = slug;
            return View(model);
        }

        await _categoryService.UpdateAsync(slug, model.Category);

        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Categories/DeleteIcon/{slug}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteIcon(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return BadRequest();

        try
        {
            await _categoryService.DeleteIconAsync(slug);

            TempData["Success"] =
                "Category icon deleted successfully.";
        }
        catch (Exception)
        {
            TempData["Error"] =
                "Unable to delete category icon.";
        }

        return RedirectToAction(nameof(Edit), new { slug });
    }

    // POST: /Admin/Categories/Delete
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryService.DeleteAsync(id);

        return RedirectToAction(nameof(Index));
    }
}