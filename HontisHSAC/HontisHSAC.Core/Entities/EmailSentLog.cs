namespace HontisHSAC.Core.Entities;

public class EmailSentLog : TEntity
{
    public long EmailSentLogId { get; set; }
    public int SentByUserId { get; set; }
    public string ToRecipients { get; set; } = string.Empty;
    public string? CcRecipients { get; set; }
    public string? BccRecipients { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string DeliveryStatus { get; set; } = "Sent";
    public string? ErrorMessage { get; set; }
    public DateTime SentOn { get; set; } = DateTime.UtcNow;

    public virtual AppUser? SentByUser { get; set; }
}
