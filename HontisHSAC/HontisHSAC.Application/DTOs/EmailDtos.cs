namespace HontisHSAC.Application.DTOs;

public class EmailFolderDto
{
    public string Name { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int UnreadCount { get; set; }
    public int TotalCount { get; set; }
}

public class EmailAttachmentDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
}

public class EmailMessageSummaryDto
{
    public string Id { get; set; } = string.Empty;
    public string UniqueId { get; set; } = string.Empty;
    public string Folder { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string PreviewText { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public bool IsRead { get; set; }
    public bool HasAttachment { get; set; }
}

public class EmailMessageDetailDto
{
    public string Id { get; set; } = string.Empty;
    public string UniqueId { get; set; } = string.Empty;
    public string Folder { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public List<string> ToAddresses { get; set; } = new();
    public List<string> CcAddresses { get; set; } = new();
    public string Subject { get; set; } = string.Empty;
    public string? BodyHtml { get; set; }
    public string? BodyText { get; set; }
    public DateTime Date { get; set; }
    public bool IsRead { get; set; }
    public List<EmailAttachmentDto> Attachments { get; set; } = new();
    public string? InReplyTo { get; set; }
    public string? MessageId { get; set; }
}

public class EmailQueryParams
{
    public string Folder { get; set; } = "INBOX";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
    public string? Search { get; set; }
    public bool? UnreadOnly { get; set; }
    public bool? HasAttachment { get; set; }
}

public class SendEmailRequest
{
    public List<string> To { get; set; } = new();
    public List<string> Cc { get; set; } = new();
    public List<string> Bcc { get; set; } = new();
    public string Subject { get; set; } = string.Empty;
    public string BodyHtml { get; set; } = string.Empty;
}

public class ReplyEmailRequest
{
    public List<string> AdditionalTo { get; set; } = new();
    public List<string> Cc { get; set; } = new();
    public string BodyHtml { get; set; } = string.Empty;
    public bool ReplyAll { get; set; } = false;
}

public class ForwardEmailRequest
{
    public List<string> To { get; set; } = new();
    public List<string> Cc { get; set; } = new();
    public string BodyHtml { get; set; } = string.Empty;
}

public class MoveMessageRequest
{
    public string TargetFolder { get; set; } = string.Empty;
}

public class MarkReadRequest
{
    public bool IsRead { get; set; }
}

public class DraftListDto
{
    public long EmailDraftId { get; set; }
    public string ToRecipients { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}

public class DraftDetailDto
{
    public long EmailDraftId { get; set; }
    public string ToRecipients { get; set; } = string.Empty;
    public string? CcRecipients { get; set; }
    public string? BccRecipients { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? BodyHtml { get; set; }
    public string? InReplyToMessageId { get; set; }
    public string? ForwardOfMessageId { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}

public class SaveDraftRequest
{
    public string ToRecipients { get; set; } = string.Empty;
    public string? CcRecipients { get; set; }
    public string? BccRecipients { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? BodyHtml { get; set; }
    public string? InReplyToMessageId { get; set; }
    public string? ForwardOfMessageId { get; set; }
}
