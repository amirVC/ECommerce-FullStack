namespace ECommerceAPI.Models;

public enum AuditSeverity
{
    Info = 0,
    Warning = 1,
    Security = 2,
    Error = 3
}

public class AuditLog
{
    public int Id { get; set; }                   
    public Guid PublicId { get; set; } = Guid.NewGuid();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

   
    public Guid? ActorPublicId { get; set; }
    public string? ActorEmail { get; set; }
    public string? ActorRole { get; set; }

 
    public string Action { get; set; } = string.Empty;
    public AuditSeverity Severity { get; set; } = AuditSeverity.Info;
    public string? EntityType { get; set; }
    public Guid? EntityPublicId { get; set; }
    public string? Message { get; set; }
    public string? OldValues { get; set; }          
    public string? NewValues { get; set; }         

    
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? TraceId { get; set; }
    public string? RequestPath { get; set; }
    public string? HttpMethod { get; set; }
}