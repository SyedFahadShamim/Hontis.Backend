namespace HontisHSAC.Core.Entities;

public class EmailDraft : TEntity
{
    public long EmailDraftId { get; set; }
    public int OwnedByUserId { get; set; }
    public string ToRecipients { get; set; } = string.Empty;
    public string? CcRecipients { get; set; }
    public string? BccRecipients { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? BodyHtml { get; set; }
    public string? InReplyToMessageId { get; set; }
    public string? ForwardOfMessageId { get; set; }
    public DateTime? UpdatedOn { get; set; }

    public virtual AppUser? OwnedByUser { get; set; }
}
