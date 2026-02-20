namespace HontisHSAC.Core.Entities;

public class AppUser : TEntity
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime? LastLoginOn { get; set; }
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }

    public virtual ICollection<AppUserRole> UserRoles { get; set; } = new List<AppUserRole>();
    public virtual ICollection<SecurityAuditLog> AuditLogsAsActor { get; set; } = new List<SecurityAuditLog>();
    public virtual ICollection<SecurityAuditLog> AuditLogsAsTarget { get; set; } = new List<SecurityAuditLog>();
}
