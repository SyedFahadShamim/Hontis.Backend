using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface IEmailService
{
    Task<List<EmailFolderDto>> GetFoldersAsync();
    Task<(List<EmailMessageSummaryDto> Messages, int TotalCount)> GetMessagesAsync(EmailQueryParams queryParams);
    Task<EmailMessageDetailDto?> GetMessageAsync(string folder, string uniqueId);
    Task SendAsync(SendEmailRequest request, string sentByUsername, int sentByUserId);
    Task ReplyAsync(string folder, string uniqueId, ReplyEmailRequest request, string sentByUsername, int sentByUserId);
    Task ForwardAsync(string folder, string uniqueId, ForwardEmailRequest request, string sentByUsername, int sentByUserId);
    Task DeleteMessageAsync(string folder, string uniqueId);
    Task MoveMessageAsync(string folder, string uniqueId, string targetFolder);
    Task MarkReadAsync(string folder, string uniqueId, bool isRead);
    Task<byte[]> GetAttachmentBytesAsync(string folder, string uniqueId, string fileName);

    Task<List<DraftListDto>> GetDraftsAsync(int userId);
    Task<DraftDetailDto?> GetDraftAsync(long draftId, int userId);
    Task<DraftDetailDto> SaveDraftAsync(SaveDraftRequest request, int userId);
    Task<DraftDetailDto> UpdateDraftAsync(long draftId, SaveDraftRequest request, int userId);
    Task DeleteDraftAsync(long draftId, int userId);
}
