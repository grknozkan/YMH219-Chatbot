namespace ChatbotApp.Models;

public sealed class ChatMessage
{
    public ChatRole Role { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string? ModelName { get; set; }
    public double? ResponseDurationMs { get; set; }

    public ChatMessage()
    {
    }

    public ChatMessage(ChatRole role, string content, string? modelName = null, double? responseDurationMs = null)
    {
        Role = role;
        Content = content;
        Timestamp = DateTime.Now;
        ModelName = modelName;
        ResponseDurationMs = responseDurationMs;
    }
}
