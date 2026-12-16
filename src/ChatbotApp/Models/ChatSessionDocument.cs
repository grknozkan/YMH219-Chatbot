namespace ChatbotApp.Models;

public sealed class ChatSessionDocument
{
    public DateTime SavedAt { get; set; } = DateTime.Now;
    public LlmProviderType Provider { get; set; } = LlmProviderType.Ollama;
    public string ModelName { get; set; } = string.Empty;
    public string SystemPrompt { get; set; } = string.Empty;
    public List<ChatMessage> Messages { get; set; } = new();
}
