using ECommerce.Web.DTOs;
using ECommerce.Web.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class UsersController : Controller
{
    private readonly IAdminUserService _userService;

    public UsersController(IAdminUserService userService)
    {
        _userService = userService;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userService.GetAllAsync();

        return View(users);
    }

    [HttpGet("{publicId:guid}")]
    public async Task<IActionResult> Details(Guid publicId)
    {
        var user = await _userService.GetByPublicIdAsync(publicId);

        if (user == null)
            return NotFound();

        return View(user);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateRole(
        Guid publicId,
        UpdateUserRoleDto dto)
    {
        await _userService.UpdateRoleAsync(publicId, dto);

        return RedirectToAction(
            nameof(Details),
            new { publicId });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid publicId)
    {
        var user = await _userService.GetByPublicIdAsync(publicId);

        if (user == null)
            return NotFound();

        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid publicId)
    {
        try
        {
            await _userService.DeleteAsync(publicId);

            TempData["Success"] = "User deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;

            return RedirectToAction(
                nameof(Delete),
                new { publicId });
        }
    }
}