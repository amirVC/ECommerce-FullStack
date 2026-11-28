using ECommerceAPI.Models;

namespace ECommerceAPI.QueryParameters;

public class AuditLogQueryParameters
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    public string? Action { get; set; }
    public string? EntityType { get; set; }
    public Guid? EntityPublicId { get; set; }
    public Guid? ActorPublicId { get; set; }
    public string? ActorEmail { get; set; }
    public AuditSeverity? Severity { get; set; }
    public string? IpAddress { get; set; }
    public string? Search { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}