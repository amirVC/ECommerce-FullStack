using ECommerce.Web.DTOs;
using ECommerce.Web.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class DeliveryMethodsController : Controller
{
    private readonly IDeliveryMethodService _service;

    public DeliveryMethodsController(IDeliveryMethodService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var methods = await _service.GetAllAsync();

        return View(methods);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateDeliveryMethodDto
        {
            IsActive = true
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateDeliveryMethodDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var created = await _service.CreateAsync(dto);

        if (created == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Could not create the delivery method.");

            return View(dto);
        }

        TempData["Success"] = "Delivery method created successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var method = await _service.GetByPublicIdAsync(id);

        if (method == null)
            return NotFound();

        var dto = new UpdateDeliveryMethodDto
        {
            Name = method.Name,
            Description = method.Description,
            Price = method.Price,
            EstimatedDaysMin = method.EstimatedDaysMin,
            EstimatedDaysMax = method.EstimatedDaysMax,
            IsActive = method.IsActive,
            SortOrder = method.SortOrder
        };

        ViewBag.PublicId = id;

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        Guid id,
        UpdateDeliveryMethodDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.PublicId = id;

            return View(dto);
        }

        var updated = await _service.UpdateAsync(id, dto);

        if (updated == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Could not update the delivery method.");

            ViewBag.PublicId = id;

            return View(dto);
        }

        TempData["Success"] = "Delivery method updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);

        TempData["Success"] = "Delivery method deleted successfully.";

        return RedirectToAction(nameof(Index));
    }
}