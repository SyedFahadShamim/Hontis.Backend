namespace HontisHSAC.Core.Entities;

public class SecurityAuditLog : TEntity
{
    public int AuditId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public int? ActorUserId { get; set; }
    public int? TargetUserId { get; set; }
    public string? EventData { get; set; }

    public virtual AppUser? ActorUser { get; set; }
    public virtual AppUser? TargetUser { get; set; }
}
