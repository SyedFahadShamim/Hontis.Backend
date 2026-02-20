namespace HontisHSAC.Core.Entities;

public class AppRole : TEntity
{
    public int RoleId { get; set; }
    public string RoleCode { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }

    public virtual ICollection<AppUserRole> UserRoles { get; set; } = new List<AppUserRole>();
    public virtual ICollection<AppRolePermission> RolePermissions { get; set; } = new List<AppRolePermission>();
}
