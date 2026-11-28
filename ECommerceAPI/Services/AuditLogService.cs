using System.Text.Json;
using System.Text.Json.Nodes;
using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.QueryParameters;
using ECommerceAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerceAPI.Services;

public class AuditLogService : IAuditLogService
{
    private const int MaxPageSize = 100;

    private static readonly HashSet<string> SensitiveKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "Password", "NewPassword", "ConfirmPassword", "PasswordHash",
        "RefreshToken", "TokenHash", "TwoFactorSecret", "Code",
        "LoginOtpCodeHash", "EmailConfirmationTokenHash",
        "PasswordResetTokenHash", "LoginChallengeTokenHash", "ChallengeToken"
    };

    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuditLogService> _logger;

    public AuditLogService(
        AppDbContext context,
        IHttpContextAccessor httpContextAccessor,
        ILogger<AuditLogService> logger)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task LogAsync(
        string action,
        AuditSeverity severity = AuditSeverity.Info,
        string? entityType = null,
        Guid? entityPublicId = null,
        string? message = null,
        object? oldValues = null,
        object? newValues = null,
        Guid? actorPublicId = null,
        string? actorEmail = null,
        string? actorRole = null,
        string? ipAddress = null)
    {
        try
        {
            var http = _httpContextAccessor.HttpContext;
            var user = http?.User;

            var entry = new AuditLog
            {
                CreatedAt = DateTime.UtcNow,
                ActorPublicId = actorPublicId ?? GetPublicId(user),
                ActorEmail = Truncate(actorEmail ?? user?.FindFirst(ClaimTypes.Email)?.Value, 256),
                ActorRole = Truncate(actorRole ?? user?.FindFirst(ClaimTypes.Role)?.Value, 50),
                Action = Truncate(action, 100)!,
                Severity = severity,
                EntityType = Truncate(entityType, 100),
                EntityPublicId = entityPublicId,
                Message = Truncate(message, 500),
                OldValues = ToSafeJson(oldValues),
                NewValues = ToSafeJson(newValues),
                IpAddress = Truncate(ipAddress ?? http?.Connection.RemoteIpAddress?.ToString(), 64),
                UserAgent = Truncate(http?.Request.Headers.UserAgent.ToString(), 256),
                TraceId = Truncate(http?.TraceIdentifier, 64),
                RequestPath = Truncate(http?.Request.Path.Value, 300),
                HttpMethod = Truncate(http?.Request.Method, 10)
            };

            _context.AuditLogs.Add(entry);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to write audit log. Action={Action}, EntityType={EntityType}, EntityPublicId={EntityPublicId}",
                action, entityType, entityPublicId);
        }
    }

    public async Task<PagedResultDto<AuditLogDto>> GetAllAsync(AuditLogQueryParameters query)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);

        var q = _context.AuditLogs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Action))
            q = q.Where(l => l.Action == query.Action);

        if (!string.IsNullOrWhiteSpace(query.EntityType))
            q = q.Where(l => l.EntityType == query.EntityType);

        if (query.EntityPublicId.HasValue)
            q = q.Where(l => l.EntityPublicId == query.EntityPublicId);

        if (query.ActorPublicId.HasValue)
            q = q.Where(l => l.ActorPublicId == query.ActorPublicId);

        if (!string.IsNullOrWhiteSpace(query.ActorEmail))
            q = q.Where(l => l.ActorEmail == query.ActorEmail);

        if (query.Severity.HasValue)
            q = q.Where(l => l.Severity == query.Severity);

        if (!string.IsNullOrWhiteSpace(query.IpAddress))
            q = q.Where(l => l.IpAddress == query.IpAddress);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{query.Search.Trim()}%";
            q = q.Where(l => l.Message != null && EF.Functions.ILike(l.Message, pattern));
        }

        if (query.FromDate.HasValue)
        {
            var from = DateTime.SpecifyKind(query.FromDate.Value.Date, DateTimeKind.Utc);
            q = q.Where(l => l.CreatedAt >= from);
        }

        if (query.ToDate.HasValue)
        {
            var to = DateTime.SpecifyKind(query.ToDate.Value.Date.AddDays(1), DateTimeKind.Utc);
            q = q.Where(l => l.CreatedAt < to);
        }

        q = q.OrderByDescending(l => l.CreatedAt);

        var total = await q.CountAsync();

        var items = await q
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new AuditLogDto
            {
                PublicId = l.PublicId,
                CreatedAt = l.CreatedAt,
                ActorPublicId = l.ActorPublicId,
                ActorEmail = l.ActorEmail,
                ActorRole = l.ActorRole,
                Action = l.Action,
                Severity = l.Severity.ToString(),
                EntityType = l.EntityType,
                EntityPublicId = l.EntityPublicId,
                Message = l.Message,
                OldValues = l.OldValues,
                NewValues = l.NewValues,
                IpAddress = l.IpAddress
            })
            .ToListAsync();

        return new PagedResultDto<AuditLogDto>
        {
            Items = items,
            CurrentPage = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }



    private static Guid? GetPublicId(ClaimsPrincipal? user) =>
        Guid.TryParse(user?.FindFirst("public_id")?.Value, out var id) ? id : null;

    private static string? Truncate(string? value, int max) =>
        string.IsNullOrEmpty(value) ? value : (value.Length <= max ? value : value[..max]);

   
    private static string? ToSafeJson(object? value)
    {
        if (value is null) return null;
        var node = JsonSerializer.SerializeToNode(value);
        Scrub(node);
        return node?.ToJsonString();
    }

    private static void Scrub(JsonNode? node)
    {
        switch (node)
        {
            case JsonObject obj:
                foreach (var key in obj.Select(p => p.Key).ToList())
                {
                    var child = obj[key];
                    if (SensitiveKeys.Contains(key))
                        obj[key] = "***";
                    else if (IsNumericId(key, child))
                        obj.Remove(key);
                    else
                        Scrub(child);
                }
                break;
            case JsonArray arr:
                foreach (var item in arr) Scrub(item);
                break;
        }
    }

    private static bool IsNumericId(string key, JsonNode? value) =>
        key.EndsWith("Id", StringComparison.OrdinalIgnoreCase)
        && value is JsonValue v
        && v.GetValueKind() == JsonValueKind.Number;
}