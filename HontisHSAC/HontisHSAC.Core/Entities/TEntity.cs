namespace HontisHSAC.Core.Entities;

public abstract class TEntity
{
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}
