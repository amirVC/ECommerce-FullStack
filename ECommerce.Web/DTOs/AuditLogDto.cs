namespace ECommerce.Web.DTOs;

public class AuditLogDto
{
    public Guid PublicId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Guid? ActorPublicId { get; set; }
    public string? ActorEmail { get; set; }
    public string? ActorRole { get; set; }

    public string Action { get; set; } = string.Empty;
    public string Severity { get; set; } = "Info";
    public string? EntityType { get; set; }
    public Guid? EntityPublicId { get; set; }
    public string? Message { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }

    public string? IpAddress { get; set; }
}

public class AuditLogPagedResultDto
{
    public List<AuditLogDto> Items { get; set; } = new();
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }

    public int TotalPages =>
        PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
}