namespace HontisHSAC.Core.Entities;

public class AppPermission : TEntity
{
    public int PermissionId { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
    public string PermissionName { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public string? Description { get; set; }

    public virtual ICollection<AppRolePermission> RolePermissions { get; set; } = new List<AppRolePermission>();
}
