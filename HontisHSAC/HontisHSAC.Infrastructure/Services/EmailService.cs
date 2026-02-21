using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.Core.Data;
using HontisHSAC.Core.Entities;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Search;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace HontisHSAC.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public EmailService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    private string EmailAddress => _configuration["Email:Address"] ?? string.Empty;
    private string EmailPassword => _configuration["Email:Password"] ?? string.Empty;
    private string DisplayName => _configuration["Email:DisplayName"] ?? "Hontis HSAC";
    private string ImapHost => _configuration["Email:ImapHost"] ?? "imap.secureserver.net";
    private int ImapPort => int.TryParse(_configuration["Email:ImapPort"], out var p) ? p : 993;
    private string SmtpHost => _configuration["Email:SmtpHost"] ?? "smtpout.secureserver.net";
    private int SmtpPort => int.TryParse(_configuration["Email:SmtpPort"], out var p) ? p : 465;

    //private async Task<ImapClient> ConnectImapAsync()
    //{
    //    try
    //    {
    //        var client = new ImapClient();
    //        await client.ConnectAsync(ImapHost, ImapPort, true);
    //        await client.AuthenticateAsync(EmailAddress, EmailPassword);
    //        return client;
    //    }
    //    catch (Exception)
    //    {
    //        throw;
    //    }
    //}
    private async Task<ImapClient> ConnectImapAsync()
    {
        try
        {
            var client = new ImapClient();

            // GoDaddy ke SSL cert issues ke liye
            client.ServerCertificateValidationCallback = (s, c, h, e) => true;

            await client.ConnectAsync(
                ImapHost,               // imap.secureserver.net
                ImapPort,               // 993
                SecureSocketOptions.SslOnConnect
            );

            // VERY IMPORTANT for GoDaddy
            //client.AuthenticationMechanisms.Remove("XOAUTH2");

            Console.WriteLine(string.Join(",", client.AuthenticationMechanisms));

            await client.AuthenticateAsync(
                EmailAddress,           // info@hontispharma.com
                EmailPassword
            );

            return client;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<List<EmailFolderDto>> GetFoldersAsync()
    {
        using var client = await ConnectImapAsync();
        var folders = new List<EmailFolderDto>();

        var personalNamespace = client.PersonalNamespaces.Count > 0
            ? client.PersonalNamespaces[0]
            : null;

        IEnumerable<IMailFolder> mailFolders;
        if (personalNamespace != null)
            mailFolders = await client.GetFoldersAsync(personalNamespace);
        else
            mailFolders = new[] { client.Inbox };

        foreach (var folder in mailFolders)
        {
            try
            {
                await folder.OpenAsync(FolderAccess.ReadOnly);
                folders.Add(new EmailFolderDto
                {
                    Name = folder.Name,
                    FullName = folder.FullName,
                    UnreadCount = folder.Unread,
                    TotalCount = folder.Count
                });
                await folder.CloseAsync();
            }
            catch
            {
                folders.Add(new EmailFolderDto
                {
                    Name = folder.Name,
                    FullName = folder.FullName,
                    UnreadCount = 0,
                    TotalCount = 0
                });
            }
        }

        await client.DisconnectAsync(true);
        return folders;
    }

    public async Task<(List<EmailMessageSummaryDto> Messages, int TotalCount)> GetMessagesAsync(EmailQueryParams queryParams)
    {
        using var client = await ConnectImapAsync();

        IMailFolder folder;
        try
        {
            folder = await client.GetFolderAsync(queryParams.Folder);
        }
        catch
        {
            folder = client.Inbox;
        }

        await folder.OpenAsync(FolderAccess.ReadOnly);

        IList<UniqueId> uids;

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var searchQuery = SearchQuery.Or(
                SearchQuery.SubjectContains(queryParams.Search),
                SearchQuery.FromContains(queryParams.Search)
            );
            uids = await folder.SearchAsync(searchQuery);
        }
        else if (queryParams.UnreadOnly == true)
        {
            uids = await folder.SearchAsync(SearchQuery.NotSeen);
        }
        else
        {
            uids = await folder.SearchAsync(SearchQuery.All);
        }

        var totalCount = uids.Count;
        var orderedUids = uids.Reverse().ToList();

        var skip = (queryParams.Page - 1) * queryParams.PageSize;
        var pageUids = orderedUids.Skip(skip).Take(queryParams.PageSize).ToList();

        var fetchedItems = await folder.FetchAsync(pageUids, MessageSummaryItems.UniqueId
            | MessageSummaryItems.Flags
            | MessageSummaryItems.Envelope
            | MessageSummaryItems.BodyStructure);

        var messages = fetchedItems.Select(item =>
        {
            var from = item.Envelope?.From?.FirstOrDefault();
            var fromName = from?.Name ?? string.Empty;
            var fromEmail = from is MailboxAddress mb ? mb.Address : string.Empty;

            var preview = string.Empty;
            if (item.TextBody != null)
            {
                try
                {
                    var part = (TextPart)folder.GetBodyPart(item.UniqueId, item.TextBody);
                    preview = part.Text?.Length > 150 ? part.Text[..150] : part.Text ?? string.Empty;
                    preview = preview.Replace("\n", " ").Replace("\r", " ").Trim();
                }
                catch { }
            }

            return new EmailMessageSummaryDto
            {
                Id = item.UniqueId.ToString(),
                UniqueId = item.UniqueId.ToString(),
                Folder = queryParams.Folder,
                FromName = fromName,
                FromEmail = fromEmail,
                Subject = item.Envelope?.Subject ?? "(No Subject)",
                PreviewText = preview,
                Date = item.Envelope?.Date?.DateTime ?? DateTime.MinValue,
                IsRead = item.Flags.HasValue && item.Flags.Value.HasFlag(MessageFlags.Seen),
                HasAttachment = item.Attachments.Any()
            };
        }).ToList();

        await folder.CloseAsync();
        await client.DisconnectAsync(true);

        return (messages, totalCount);
    }

    public async Task<EmailMessageDetailDto?> GetMessageAsync(string folderName, string uniqueId)
    {
        if (!uint.TryParse(uniqueId, out var uid))
            return null;

        using var client = await ConnectImapAsync();

        IMailFolder folder;
        try
        {
            folder = await client.GetFolderAsync(folderName);
        }
        catch
        {
            folder = client.Inbox;
        }

        await folder.OpenAsync(FolderAccess.ReadWrite);

        var message = await folder.GetMessageAsync(new UniqueId(uid));
        if (message == null)
        {
            await folder.CloseAsync();
            await client.DisconnectAsync(true);
            return null;
        }

        await folder.AddFlagsAsync(new UniqueId(uid), MessageFlags.Seen, true);

        var fromAddress = message.From.OfType<MailboxAddress>().FirstOrDefault();

        var attachments = message.Attachments
            .OfType<MimePart>()
            .Select(a => new EmailAttachmentDto
            {
                FileName = a.FileName ?? "attachment",
                ContentType = a.ContentType.MimeType,
                SizeBytes = a.Content?.Stream != null ? 0 : 0
            }).ToList();

        var dto = new EmailMessageDetailDto
        {
            Id = uniqueId,
            UniqueId = uniqueId,
            Folder = folderName,
            FromName = fromAddress?.Name ?? string.Empty,
            FromEmail = fromAddress?.Address ?? string.Empty,
            ToAddresses = message.To.OfType<MailboxAddress>().Select(a => a.ToString()).ToList(),
            CcAddresses = message.Cc.OfType<MailboxAddress>().Select(a => a.ToString()).ToList(),
            Subject = message.Subject ?? "(No Subject)",
            BodyHtml = message.HtmlBody,
            BodyText = message.TextBody,
            Date = message.Date.DateTime,
            IsRead = true,
            Attachments = attachments,
            InReplyTo = message.InReplyTo,
            MessageId = message.MessageId
        };

        await folder.CloseAsync();
        await client.DisconnectAsync(true);

        return dto;
    }

    public async Task SendAsync(SendEmailRequest request, string sentByUsername, int sentByUserId)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(DisplayName, EmailAddress));

        foreach (var to in request.To)
            message.To.Add(MailboxAddress.Parse(to));
        foreach (var cc in request.Cc)
            message.Cc.Add(MailboxAddress.Parse(cc));
        foreach (var bcc in request.Bcc)
            message.Bcc.Add(MailboxAddress.Parse(bcc));

        message.Subject = request.Subject;

        var bodyBuilder = new BodyBuilder { HtmlBody = request.BodyHtml };
        message.Body = bodyBuilder.ToMessageBody();

        await SendMimeMessageAsync(message);
        await LogSentEmailAsync(request.To, request.Cc, request.Bcc, request.Subject, sentByUserId, "Sent");
    }

    public async Task ReplyAsync(string folderName, string uniqueId, ReplyEmailRequest request, string sentByUsername, int sentByUserId)
    {
        if (!uint.TryParse(uniqueId, out var uid))
            throw new InvalidOperationException("Invalid message ID.");

        using var imap = await ConnectImapAsync();
        IMailFolder folder;
        try { folder = await imap.GetFolderAsync(folderName); }
        catch { folder = imap.Inbox; }

        await folder.OpenAsync(FolderAccess.ReadOnly);
        var original = await folder.GetMessageAsync(new UniqueId(uid));
        await folder.CloseAsync();
        await imap.DisconnectAsync(true);

        var reply = new MimeMessage();
        reply.From.Add(new MailboxAddress(DisplayName, EmailAddress));

        if (request.ReplyAll)
        {
            var originalFrom = original.From.OfType<MailboxAddress>()
                .Where(a => !a.Address.Equals(EmailAddress, StringComparison.OrdinalIgnoreCase));
            foreach (var addr in originalFrom)
                reply.To.Add(addr);

            var originalTo = original.To.OfType<MailboxAddress>()
                .Where(a => !a.Address.Equals(EmailAddress, StringComparison.OrdinalIgnoreCase));
            foreach (var addr in originalTo)
                reply.Cc.Add(addr);

            var originalCc = original.Cc.OfType<MailboxAddress>()
                .Where(a => !a.Address.Equals(EmailAddress, StringComparison.OrdinalIgnoreCase));
            foreach (var addr in originalCc)
                reply.Cc.Add(addr);
        }
        else
        {
            var replyTo = original.ReplyTo.Count > 0 ? original.ReplyTo : original.From;
            foreach (var addr in replyTo.OfType<MailboxAddress>())
                reply.To.Add(addr);
        }

        foreach (var addr in request.AdditionalTo)
            reply.To.Add(MailboxAddress.Parse(addr));
        foreach (var addr in request.Cc)
            reply.Cc.Add(MailboxAddress.Parse(addr));

        reply.Subject = original.Subject?.StartsWith("Re:", StringComparison.OrdinalIgnoreCase) == true
            ? original.Subject
            : $"Re: {original.Subject}";

        reply.InReplyTo = original.MessageId;
        foreach (var id in original.References)
            reply.References.Add(id);
        reply.References.Add(original.MessageId);

        var quoteHtml = $"<br/><br/><div style='border-left:2px solid #ccc;padding-left:10px;color:#555'>" +
                        $"<p><b>On {original.Date:ddd, MMM d, yyyy} at {original.Date:h:mm tt}, " +
                        $"{original.From.FirstOrDefault()} wrote:</b></p>" +
                        $"{original.HtmlBody ?? original.TextBody?.Replace("\n", "<br/>") ?? string.Empty}</div>";

        var bodyBuilder = new BodyBuilder { HtmlBody = request.BodyHtml + quoteHtml };
        reply.Body = bodyBuilder.ToMessageBody();

        await SendMimeMessageAsync(reply);

        var toList = reply.To.OfType<MailboxAddress>().Select(a => a.Address).ToList();
        var ccList = reply.Cc.OfType<MailboxAddress>().Select(a => a.Address).ToList();
        await LogSentEmailAsync(toList, ccList, new List<string>(), reply.Subject, sentByUserId, "Sent");
    }

    public async Task ForwardAsync(string folderName, string uniqueId, ForwardEmailRequest request, string sentByUsername, int sentByUserId)
    {
        if (!uint.TryParse(uniqueId, out var uid))
            throw new InvalidOperationException("Invalid message ID.");

        using var imap = await ConnectImapAsync();
        IMailFolder folder;
        try { folder = await imap.GetFolderAsync(folderName); }
        catch { folder = imap.Inbox; }

        await folder.OpenAsync(FolderAccess.ReadOnly);
        var original = await folder.GetMessageAsync(new UniqueId(uid));
        await folder.CloseAsync();
        await imap.DisconnectAsync(true);

        var fwd = new MimeMessage();
        fwd.From.Add(new MailboxAddress(DisplayName, EmailAddress));

        foreach (var addr in request.To)
            fwd.To.Add(MailboxAddress.Parse(addr));
        foreach (var addr in request.Cc)
            fwd.Cc.Add(MailboxAddress.Parse(addr));

        fwd.Subject = original.Subject?.StartsWith("Fwd:", StringComparison.OrdinalIgnoreCase) == true
            ? original.Subject
            : $"Fwd: {original.Subject}";

        var forwardedHtml = $"<br/><br/><hr/><p><b>---------- Forwarded message ----------</b><br/>" +
                            $"From: {original.From.FirstOrDefault()}<br/>" +
                            $"Date: {original.Date:ddd, MMM d, yyyy} at {original.Date:h:mm tt}<br/>" +
                            $"Subject: {original.Subject}<br/>" +
                            $"To: {original.To.FirstOrDefault()}</p>" +
                            $"{original.HtmlBody ?? original.TextBody?.Replace("\n", "<br/>") ?? string.Empty}";

        var bodyBuilder = new BodyBuilder { HtmlBody = request.BodyHtml + forwardedHtml };
        fwd.Body = bodyBuilder.ToMessageBody();

        await SendMimeMessageAsync(fwd);

        var toList = request.To;
        var ccList = request.Cc;
        await LogSentEmailAsync(toList, ccList, new List<string>(), fwd.Subject, sentByUserId, "Sent");
    }

    public async Task DeleteMessageAsync(string folderName, string uniqueId)
    {
        if (!uint.TryParse(uniqueId, out var uid))
            throw new InvalidOperationException("Invalid message ID.");

        using var client = await ConnectImapAsync();

        IMailFolder folder;
        try { folder = await client.GetFolderAsync(folderName); }
        catch { folder = client.Inbox; }

        await folder.OpenAsync(FolderAccess.ReadWrite);

        IMailFolder? trash = null;
        try { trash = client.GetFolder(SpecialFolder.Trash); } catch { }

        if (trash != null && trash.FullName != folder.FullName)
            await folder.MoveToAsync(new UniqueId(uid), trash);
        else
            await folder.AddFlagsAsync(new UniqueId(uid), MessageFlags.Deleted, true);

        await folder.CloseAsync();
        await client.DisconnectAsync(true);
    }

    public async Task MoveMessageAsync(string folderName, string uniqueId, string targetFolder)
    {
        if (!uint.TryParse(uniqueId, out var uid))
            throw new InvalidOperationException("Invalid message ID.");

        using var client = await ConnectImapAsync();

        IMailFolder source;
        try { source = await client.GetFolderAsync(folderName); }
        catch { source = client.Inbox; }

        IMailFolder target;
        try { target = await client.GetFolderAsync(targetFolder); }
        catch { throw new InvalidOperationException($"Folder '{targetFolder}' not found."); }

        await source.OpenAsync(FolderAccess.ReadWrite);
        await source.MoveToAsync(new UniqueId(uid), target);
        await source.CloseAsync();
        await client.DisconnectAsync(true);
    }

    public async Task MarkReadAsync(string folderName, string uniqueId, bool isRead)
    {
        if (!uint.TryParse(uniqueId, out var uid))
            throw new InvalidOperationException("Invalid message ID.");

        using var client = await ConnectImapAsync();

        IMailFolder folder;
        try { folder = await client.GetFolderAsync(folderName); }
        catch { folder = client.Inbox; }

        await folder.OpenAsync(FolderAccess.ReadWrite);

        if (isRead)
            await folder.AddFlagsAsync(new UniqueId(uid), MessageFlags.Seen, true);
        else
            await folder.RemoveFlagsAsync(new UniqueId(uid), MessageFlags.Seen, true);

        await folder.CloseAsync();
        await client.DisconnectAsync(true);
    }

    public async Task<byte[]> GetAttachmentBytesAsync(string folderName, string uniqueId, string fileName)
    {
        if (!uint.TryParse(uniqueId, out var uid))
            throw new InvalidOperationException("Invalid message ID.");

        using var client = await ConnectImapAsync();

        IMailFolder folder;
        try { folder = await client.GetFolderAsync(folderName); }
        catch { folder = client.Inbox; }

        await folder.OpenAsync(FolderAccess.ReadOnly);
        var message = await folder.GetMessageAsync(new UniqueId(uid));
        await folder.CloseAsync();
        await client.DisconnectAsync(true);

        var attachment = message.Attachments
            .OfType<MimePart>()
            .FirstOrDefault(a => a.FileName == fileName);

        if (attachment == null)
            throw new FileNotFoundException($"Attachment '{fileName}' not found.");

        using var ms = new MemoryStream();
        await attachment.Content.DecodeToAsync(ms);
        return ms.ToArray();
    }

    public async Task<List<DraftListDto>> GetDraftsAsync(int userId)
    {
        return await _context.EmailDrafts
            .Where(d => d.OwnedByUserId == userId && d.IsActive)
            .OrderByDescending(d => d.UpdatedOn ?? d.CreatedOn)
            .Select(d => new DraftListDto
            {
                EmailDraftId = d.EmailDraftId,
                ToRecipients = d.ToRecipients,
                Subject = d.Subject,
                CreatedOn = d.CreatedOn,
                UpdatedOn = d.UpdatedOn
            })
            .ToListAsync();
    }

    public async Task<DraftDetailDto?> GetDraftAsync(long draftId, int userId)
    {
        var draft = await _context.EmailDrafts
            .FirstOrDefaultAsync(d => d.EmailDraftId == draftId && d.OwnedByUserId == userId && d.IsActive);

        if (draft == null) return null;

        return MapDraftToDto(draft);
    }

    public async Task<DraftDetailDto> SaveDraftAsync(SaveDraftRequest request, int userId)
    {
        var draft = new EmailDraft
        {
            OwnedByUserId = userId,
            ToRecipients = request.ToRecipients,
            CcRecipients = request.CcRecipients,
            BccRecipients = request.BccRecipients,
            Subject = request.Subject,
            BodyHtml = request.BodyHtml,
            InReplyToMessageId = request.InReplyToMessageId,
            ForwardOfMessageId = request.ForwardOfMessageId
        };

        await _context.EmailDrafts.AddAsync(draft);
        await _context.SaveChangesAsync();
        return MapDraftToDto(draft);
    }

    public async Task<DraftDetailDto> UpdateDraftAsync(long draftId, SaveDraftRequest request, int userId)
    {
        var draft = await _context.EmailDrafts
            .FirstOrDefaultAsync(d => d.EmailDraftId == draftId && d.OwnedByUserId == userId && d.IsActive);

        if (draft == null)
            throw new InvalidOperationException("Draft not found.");

        draft.ToRecipients = request.ToRecipients;
        draft.CcRecipients = request.CcRecipients;
        draft.BccRecipients = request.BccRecipients;
        draft.Subject = request.Subject;
        draft.BodyHtml = request.BodyHtml;
        draft.InReplyToMessageId = request.InReplyToMessageId;
        draft.ForwardOfMessageId = request.ForwardOfMessageId;
        draft.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapDraftToDto(draft);
    }

    public async Task DeleteDraftAsync(long draftId, int userId)
    {
        var draft = await _context.EmailDrafts
            .FirstOrDefaultAsync(d => d.EmailDraftId == draftId && d.OwnedByUserId == userId);

        if (draft == null)
            throw new InvalidOperationException("Draft not found.");

        draft.IsActive = false;
        draft.UpdatedOn = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    private async Task SendMimeMessageAsync(MimeMessage message)
    {
        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(SmtpHost, SmtpPort, true);
        await smtp.AuthenticateAsync(EmailAddress, EmailPassword);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }

    private async Task LogSentEmailAsync(List<string> to, List<string> cc, List<string> bcc, string subject, int userId, string status)
    {
        var log = new EmailSentLog
        {
            SentByUserId = userId,
            ToRecipients = string.Join("; ", to),
            CcRecipients = cc.Count > 0 ? string.Join("; ", cc) : null,
            BccRecipients = bcc.Count > 0 ? string.Join("; ", bcc) : null,
            Subject = subject,
            DeliveryStatus = status,
            SentOn = DateTime.UtcNow
        };

        await _context.EmailSentLogs.AddAsync(log);
        await _context.SaveChangesAsync();
    }

    private static DraftDetailDto MapDraftToDto(EmailDraft draft) => new DraftDetailDto
    {
        EmailDraftId = draft.EmailDraftId,
        ToRecipients = draft.ToRecipients,
        CcRecipients = draft.CcRecipients,
        BccRecipients = draft.BccRecipients,
        Subject = draft.Subject,
        BodyHtml = draft.BodyHtml,
        InReplyToMessageId = draft.InReplyToMessageId,
        ForwardOfMessageId = draft.ForwardOfMessageId,
        CreatedOn = draft.CreatedOn,
        UpdatedOn = draft.UpdatedOn
    };
}
