using ChatbotApp.Models;

namespace ChatbotApp.Services.Interfaces;

public interface IChatServisi : IDisposable
{
    IReadOnlyList<ChatMessage> KonusmaGecmisi { get; }
    ChatSettings Ayarlar { get; }
    string LastRequestJsonPreview { get; }
    string LastResponseJsonPreview { get; }

    Task<ChatResponseResult> SendMessageAsync(string userMessage, CancellationToken cancellationToken = default);
    Task<string> TestConnectionAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetAvailableModelsAsync(CancellationToken cancellationToken = default);

    void ClearHistory();
    void LoadHistory(IEnumerable<ChatMessage> messages);
    void UpdateSettings(ChatSettings newSettings);
    void SetSystemPrompt(string systemPrompt);
}
