namespace ChatbotApp.Models;

public sealed class ChatSettings
{
    public LlmProviderType Provider { get; set; } = LlmProviderType.Ollama;
    public string OllamaBaseUrl { get; set; } = "http://localhost:11434";
    public string CloudApiEndpoint { get; set; } = "https://api.openai.com/v1/chat/completions";
    public string CloudApiKey { get; set; } = string.Empty;
    public string ModelName { get; set; } = "qwen2.5:latest";
    public string SystemPrompt { get; set; } = SystemRolePreset.DefaultPrompt;
    public double Temperature { get; set; } = 0.7;
    public int TimeoutSeconds { get; set; } = 120;
    public int MaxContextMessages { get; set; } = 40;

    public ChatSettings Clone()
    {
        return new ChatSettings
        {
            Provider = Provider,
            OllamaBaseUrl = OllamaBaseUrl,
            CloudApiEndpoint = CloudApiEndpoint,
            CloudApiKey = CloudApiKey,
            ModelName = ModelName,
            SystemPrompt = SystemPrompt,
            Temperature = Temperature,
            TimeoutSeconds = TimeoutSeconds,
            MaxContextMessages = MaxContextMessages
        };
    }
}
