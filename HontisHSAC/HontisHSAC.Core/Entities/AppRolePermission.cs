namespace HontisHSAC.Core.Entities;

public class AppRolePermission : TEntity
{
    public int RolePermissionId { get; set; }
    public int RoleId { get; set; }
    public int PermissionId { get; set; }
    public DateTime GrantedOn { get; set; } = DateTime.UtcNow;
    public string GrantedBy { get; set; } = "system";

    public virtual AppRole Role { get; set; } = null!;
    public virtual AppPermission Permission { get; set; } = null!;
}
