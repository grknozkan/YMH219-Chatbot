namespace ChatbotApp.Models;

public sealed class ChatResponseResult
{
    public required ChatMessage AssistantMessage { get; init; }
    public required string ModelUsed { get; init; }
    public required TimeSpan Duration { get; init; }
    public required int TotalMessagesInContext { get; init; }
    public string RequestJsonPreview { get; init; } = string.Empty;
    public string ResponseJsonPreview { get; init; } = string.Empty;
}
