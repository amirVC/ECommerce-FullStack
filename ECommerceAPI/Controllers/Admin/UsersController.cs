using ECommerceAPI.DTOs;
using ECommerceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Controllers.Admin;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IAdminUserService _userService;

    public UsersController(IAdminUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllAsync();
        return Ok(users);
    }

    [HttpGet("{publicId:guid}")]
    public async Task<IActionResult> GetByPublicId(Guid publicId)
    {
        var user = await _userService.GetByPublicIdAsync(publicId);

        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpPut("{publicId:guid}/role")]
    public async Task<IActionResult> UpdateRole(
        Guid publicId,
        [FromBody] UpdateUserRoleDto dto)
    {
        await _userService.UpdateRoleAsync(publicId, dto);
        return NoContent();
    }

    [HttpDelete("{publicId:guid}")]
    public async Task<IActionResult> Delete(Guid publicId)
    {
        await _userService.DeleteAsync(publicId);
        return NoContent();
    }
}