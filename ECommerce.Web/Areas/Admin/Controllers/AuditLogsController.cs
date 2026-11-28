using ECommerce.Web.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class AuditLogsController : Controller
{
    private readonly IAdminAuditLogService _auditLogService;

    public AuditLogsController(IAdminAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    public async Task<IActionResult> Index(
        int page = 1,
        string? logAction = null,
        string? entityType = null,
        Guid? actorPublicId = null,
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        var result = await _auditLogService.GetAllAsync(
            page, 20, logAction, entityType, actorPublicId, fromDate, toDate);

        ViewBag.CurrentPage = result.CurrentPage;
        ViewBag.TotalPages = result.TotalPages;

        ViewBag.LogAction = logAction;
        ViewBag.EntityType = entityType;
        ViewBag.ActorPublicId = actorPublicId;
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

        return View(result.Items);
    }
}