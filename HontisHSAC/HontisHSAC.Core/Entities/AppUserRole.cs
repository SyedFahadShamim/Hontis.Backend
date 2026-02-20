namespace HontisHSAC.Core.Entities;

public class AppUserRole : TEntity
{
    public int UserRoleId { get; set; }
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public DateTime AssignedOn { get; set; } = DateTime.UtcNow;
    public string AssignedBy { get; set; } = "system";

    public virtual AppUser User { get; set; } = null!;
    public virtual AppRole Role { get; set; } = null!;
}
