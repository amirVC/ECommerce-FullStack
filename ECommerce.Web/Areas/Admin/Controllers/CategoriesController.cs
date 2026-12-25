using ECommerce.Web.DTOs;
using ECommerce.Web.Interfaces;
using ECommerce.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class CategoriesController : Controller
{
    private readonly IAdminCategoryService _categoryService;

    public CategoriesController(IAdminCategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllAsync();

        categories = categories
            .OrderByDescending(c => c.Id)
            .ToList();

        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new AdminCreateCategoryViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminCreateCategoryViewModel model)
    {
        model.Category ??= new AdminCreateCategoryDto();

        // Generate slug automatically when the slug field is empty.
        if (string.IsNullOrWhiteSpace(model.Category.Slug))
        {
            var generatedSlug = GenerateSlug(model.Category.Name);

            model.Category.Slug = generatedSlug;

            // The original empty slug generated a Required validation error.
            // Remove it because we have generated the slug ourselves.
            ModelState.Remove("Category.Slug");

            // A slug cannot be generated from an empty or unsupported name.
            if (string.IsNullOrWhiteSpace(generatedSlug) &&
                !string.IsNullOrWhiteSpace(model.Category.Name))
            {
                ModelState.AddModelError(
                    "Category.Slug",
                    "A valid slug could not be generated. Please enter a slug manually.");
            }
        }

        if (!ModelState.IsValid)
        {
            if (IsAjaxRequest())
            {
                return BadRequest(new
                {
                    success = false,
                    errors = GetModelStateErrors()
                });
            }

            return View(model);
        }

        try
        {
            var createdCategory = await _categoryService.CreateAsync(
                model.Category);

            const string message = "Category created successfully.";

            if (IsAjaxRequest())
            {
                return Json(new
                {
                    success = true,
                    message,
                    category = createdCategory
                });
            }

            TempData["Success"] = message;

            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            if (IsAjaxRequest())
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to create the category. Please check your information and try again."
                });
            }

            ModelState.AddModelError(
                string.Empty,
                "Unable to create the category. Please try again.");

            return View(model);
        }
    }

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
            if (IsAjaxRequest())
            {
                return BadRequest(new
                {
                    success = false,
                    errors = GetModelStateErrors()
                });
            }

            ViewBag.Slug = slug;

            return View(model);
        }

        try
        {
            var updatedCategory = await _categoryService.UpdateAsync(
                slug,
                model.Category);

            const string message = "Category updated successfully.";

            if (IsAjaxRequest())
            {
                return Json(new
                {
                    success = true,
                    message,
                    category = updatedCategory
                });
            }

            TempData["Success"] = message;

            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            if (IsAjaxRequest())
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to update the category. Please try again."
                });
            }

            ViewBag.Slug = slug;

            ModelState.AddModelError(
                string.Empty,
                "Unable to update the category. Please try again.");

            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteIcon(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return BadRequest();

        try
        {
            await _categoryService.DeleteIconAsync(slug);

            const string message = "Category icon deleted successfully.";

            if (IsAjaxRequest())
            {
                return Json(new
                {
                    success = true,
                    message
                });
            }

            TempData["Success"] = message;
        }
        catch (Exception)
        {
            if (IsAjaxRequest())
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to delete the category icon."
                });
            }

            TempData["Error"] = "Unable to delete category icon.";
        }

        return RedirectToAction(nameof(Edit), new { slug });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryService.DeleteAsync(id);

        TempData["Success"] = "Category deleted successfully.";

        return RedirectToAction(nameof(Index));
    }

    private bool IsAjaxRequest()
    {
        return Request.Headers["X-Requested-With"] == "XMLHttpRequest";
    }

    private Dictionary<string, string[]> GetModelStateErrors()
    {
        return ModelState
            .Where(x => x.Value != null && x.Value.Errors.Count > 0)
            .ToDictionary(
                x => x.Key,
                x => x.Value!.Errors
                    .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                        ? "Invalid value."
                        : e.ErrorMessage)
                    .ToArray()
            );
    }

    private static string GenerateSlug(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        value = value.Trim().ToLowerInvariant();

        value = value.Replace("'", "")
                     .Replace("’", "");

        value = Regex.Replace(value, @"[^a-z0-9\s-]", "");

        value = Regex.Replace(value, @"[\s-]+", "-");

        return value.Trim('-');
    }
}