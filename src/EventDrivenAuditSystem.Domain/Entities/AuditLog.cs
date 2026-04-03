namespace EventDrivenAuditSystem.Domain.Entities;

public class AuditLog : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? Metadata { get; set; } 
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
