using ChatbotApp.Models;

namespace ChatbotApp.Services.Interfaces;

public interface IChatHistoryStorageService
{
    Task SaveAsJsonAsync(string filePath, ChatSessionDocument document, CancellationToken cancellationToken = default);
    Task<ChatSessionDocument> LoadFromJsonAsync(string filePath, CancellationToken cancellationToken = default);
    Task ExportAsTextAsync(string filePath, ChatSessionDocument document, CancellationToken cancellationToken = default);
}
