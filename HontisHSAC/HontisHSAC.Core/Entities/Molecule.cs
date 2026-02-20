namespace HontisHSAC.Core.Entities;

public class Molecule : TEntity
{
    public long MoleculeId { get; set; }
    public string MoleculeCode { get; set; } = string.Empty;
    public string MoleculeName { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string? UpdatedBy { get; set; }
}


