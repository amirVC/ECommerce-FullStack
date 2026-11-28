using ECommerceAPI.DTOs;
using ECommerceAPI.Models;
using ECommerceAPI.QueryParameters;

namespace ECommerceAPI.Services.Interfaces;

public interface IAuditLogService
{
    Task LogAsync(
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
        string? ipAddress = null);

    Task<PagedResultDto<AuditLogDto>> GetAllAsync(AuditLogQueryParameters query);
}