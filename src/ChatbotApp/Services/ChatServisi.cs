using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using ChatbotApp.Exceptions;
using ChatbotApp.Models;
using ChatbotApp.Services.Interfaces;

namespace ChatbotApp.Services;

/// <summary>
/// LLM (Ollama veya OpenAI-uyumlu API) ile haberleşme, konuşma geçmişi (bağlam) yönetimi
/// ve hata kontrolünü kapsülleyen temel servis sınıfı.
/// </summary>
public sealed class ChatServisi : IChatServisi
{
    private readonly HttpClient _httpClient;
    private readonly List<ChatMessage> _konusmaGecmisi = new();
    private ChatSettings _ayarlar;
    private bool _disposed;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true
    };

    public IReadOnlyList<ChatMessage> KonusmaGecmisi => _konusmaGecmisi.AsReadOnly();
    public ChatSettings Ayarlar => _ayarlar.Clone();
    public string LastRequestJsonPreview { get; private set; } = string.Empty;
    public string LastResponseJsonPreview { get; private set; } = string.Empty;

    public ChatServisi(ChatSettings? initialSettings = null, HttpClient? httpClient = null)
    {
        _ayarlar = initialSettings?.Clone() ?? new ChatSettings();
        _httpClient = httpClient ?? new HttpClient();
        _httpClient.Timeout = Timeout.InfiniteTimeSpan; // Zaman aşımı istek bazlı CancellationTokenSource ile yönetilir
    }

    public void UpdateSettings(ChatSettings newSettings)
    {
        ArgumentNullException.ThrowIfNull(newSettings);
        _ayarlar = newSettings.Clone();
    }

    public void SetSystemPrompt(string systemPrompt)
    {
        _ayarlar.SystemPrompt = systemPrompt?.Trim() ?? string.Empty;
    }

    public void ClearHistory()
    {
        _konusmaGecmisi.Clear();
    }

    public void LoadHistory(IEnumerable<ChatMessage> messages)
    {
        ArgumentNullException.ThrowIfNull(messages);
        _konusmaGecmisi.Clear();
        foreach (var message in messages)
        {
            if (message.Role == ChatRole.System)
            {
                continue;
            }

            _konusmaGecmisi.Add(new ChatMessage
            {
                Role = message.Role,
                Content = message.Content,
                Timestamp = message.Timestamp,
                ModelName = message.ModelName,
                ResponseDurationMs = message.ResponseDurationMs
            });
        }
    }

    public async Task<ChatResponseResult> SendMessageAsync(string userMessage, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (string.IsNullOrWhiteSpace(userMessage))
        {
            throw new LlmConfigurationException("Gönderilecek mesaj boş olamaz.");
        }

        ValidateSettings(_ayarlar);

        string trimmedUserMessage = userMessage.Trim();
        var payloadMessages = BuildContextPayload(trimmedUserMessage);

        string requestUrl;
        string requestJson;

        if (_ayarlar.Provider == LlmProviderType.Ollama)
        {
            requestUrl = CombineUrl(_ayarlar.OllamaBaseUrl, "/api/chat");
            var ollamaPayload = new OllamaChatRequestDto(
                Model: _ayarlar.ModelName.Trim(),
                Messages: payloadMessages,
                Stream: false,
                Options: new OllamaOptionsDto(Math.Round(_ayarlar.Temperature, 2)));
            requestJson = JsonSerializer.Serialize(ollamaPayload, JsonOptions);
        }
        else
        {
            requestUrl = _ayarlar.CloudApiEndpoint.Trim();
            var openAiPayload = new OpenAiChatRequestDto(
                Model: _ayarlar.ModelName.Trim(),
                Messages: payloadMessages,
                Temperature: Math.Round(_ayarlar.Temperature, 2),
                Stream: false);
            requestJson = JsonSerializer.Serialize(openAiPayload, JsonOptions);
        }

        LastRequestJsonPreview = requestJson;

        using var request = new HttpRequestMessage(HttpMethod.Post, requestUrl)
        {
            Content = new StringContent(requestJson, Encoding.UTF8, "application/json")
        };

        if (_ayarlar.Provider == LlmProviderType.OpenAiCompatible && !string.IsNullOrWhiteSpace(_ayarlar.CloudApiKey))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _ayarlar.CloudApiKey.Trim());
        }

        var stopwatch = Stopwatch.StartNew();
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(Math.Clamp(_ayarlar.TimeoutSeconds, 5, 600)));

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseContentRead, timeoutCts.Token);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException ex)
        {
            throw new LlmConnectionException(
                $"LLM servisi {_ayarlar.TimeoutSeconds} saniye içinde yanıt vermedi (zaman aşımı). " +
                "Model ilk kez yükleniyorsa birkaç saniye sonra tekrar deneyebilirsiniz.",
                ex.Message,
                ex);
        }
        catch (HttpRequestException ex)
        {
            throw BuildConnectionException(requestUrl, ex);
        }
        catch (UriFormatException ex)
        {
            throw new LlmConfigurationException($"Geçersiz servis adresi: {ex.Message}");
        }

        using (response)
        {
            string responseBody = await response.Content.ReadAsStringAsync(timeoutCts.Token);
            stopwatch.Stop();

            LastResponseJsonPreview = TryFormatJson(responseBody);

            if (!response.IsSuccessStatusCode)
            {
                throw BuildHttpStatusException(response.StatusCode, responseBody);
            }

            string assistantContent = ParseAssistantReply(responseBody, _ayarlar.Provider);
            if (string.IsNullOrWhiteSpace(assistantContent))
            {
                throw new LlmServiceException(
                    "LLM servisi boş bir yanıt döndürdü. Farklı bir model veya mesaj ile tekrar deneyin.",
                    responseBody,
                    response.StatusCode);
            }

            var userEntry = new ChatMessage(ChatRole.User, trimmedUserMessage);
            var assistantEntry = new ChatMessage(
                ChatRole.Assistant,
                assistantContent.Trim(),
                _ayarlar.ModelName.Trim(),
                stopwatch.Elapsed.TotalMilliseconds);

            _konusmaGecmisi.Add(userEntry);
            _konusmaGecmisi.Add(assistantEntry);

            return new ChatResponseResult
            {
                AssistantMessage = assistantEntry,
                ModelUsed = _ayarlar.ModelName.Trim(),
                Duration = stopwatch.Elapsed,
                TotalMessagesInContext = _konusmaGecmisi.Count,
                RequestJsonPreview = LastRequestJsonPreview,
                ResponseJsonPreview = LastResponseJsonPreview
            };
        }
    }

    public async Task<string> TestConnectionAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (_ayarlar.Provider == LlmProviderType.Ollama)
        {
            var models = await GetAvailableModelsAsync(cancellationToken);
            if (models.Count == 0)
            {
                return $"Ollama servisine bağlanıldı ({_ayarlar.OllamaBaseUrl}), ancak yüklü model bulunamadı. " +
                       "'ollama pull qwen2.5' komutu ile bir model indirebilirsiniz.";
            }

            return $"Ollama bağlantısı başarılı ({_ayarlar.OllamaBaseUrl}). Yüklü model sayısı: {models.Count} ({string.Join(", ", models.Take(5))}).";
        }

        ValidateSettings(_ayarlar);
        var pingResult = await SendMessageAsync("Kısaca 'Bağlantı başarılı' yaz.", cancellationToken);
        // Test mesajını sohbet bağlamından çıkar
        if (_konusmaGecmisi.Count >= 2)
        {
            _konusmaGecmisi.RemoveRange(_konusmaGecmisi.Count - 2, 2);
        }

        return $"Bulut API bağlantısı başarılı ({pingResult.ModelUsed}, {pingResult.Duration.TotalSeconds:0.00} sn).";
    }

    public async Task<IReadOnlyList<string>> GetAvailableModelsAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (_ayarlar.Provider != LlmProviderType.Ollama)
        {
            return new[] { "gpt-4o-mini", "gpt-4.1-mini", "llama-3.3-70b-versatile", "gemini-2.5-flash" };
        }

        if (string.IsNullOrWhiteSpace(_ayarlar.OllamaBaseUrl) || !Uri.TryCreate(_ayarlar.OllamaBaseUrl, UriKind.Absolute, out _))
        {
            throw new LlmConfigurationException("Geçerli bir Ollama sunucu adresi girin (ör. http://localhost:11434).");
        }

        string tagsUrl = CombineUrl(_ayarlar.OllamaBaseUrl, "/api/tags");
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(10));

        try
        {
            using var response = await _httpClient.GetAsync(tagsUrl, timeoutCts.Token);
            string body = await response.Content.ReadAsStringAsync(timeoutCts.Token);

            if (!response.IsSuccessStatusCode)
            {
                throw BuildHttpStatusException(response.StatusCode, body);
            }

            using var doc = JsonDocument.Parse(body);
            var models = new List<string>();

            if (doc.RootElement.TryGetProperty("models", out var modelsElement) &&
                modelsElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in modelsElement.EnumerateArray())
                {
                    if (item.TryGetProperty("name", out var nameProp))
                    {
                        string? name = nameProp.GetString();
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            models.Add(name);
                        }
                    }
                }
            }

            return models;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException ex)
        {
            throw new LlmConnectionException(
                $"Ollama servisine ({_ayarlar.OllamaBaseUrl}) 10 saniye içinde ulaşılamadı.",
                ex.Message,
                ex);
        }
        catch (HttpRequestException ex)
        {
            throw BuildConnectionException(tagsUrl, ex);
        }
        catch (JsonException ex)
        {
            throw new LlmServiceException(
                "Ollama model listesi çözümlenirken geçersiz JSON yanıtı alındı.",
                ex.Message,
                innerException: ex);
        }
    }

    private List<ApiMessageDto> BuildContextPayload(string newUserMessage)
    {
        var messages = new List<ApiMessageDto>();

        if (!string.IsNullOrWhiteSpace(_ayarlar.SystemPrompt))
        {
            messages.Add(new ApiMessageDto("system", _ayarlar.SystemPrompt.Trim()));
        }

        int maxHistory = Math.Clamp(_ayarlar.MaxContextMessages, 2, 200);
        int skipCount = Math.Max(0, _konusmaGecmisi.Count - maxHistory);

        foreach (var msg in _konusmaGecmisi.Skip(skipCount))
        {
            messages.Add(new ApiMessageDto(msg.Role.ToApiRole(), msg.Content));
        }

        messages.Add(new ApiMessageDto("user", newUserMessage));
        return messages;
    }

    private static string ParseAssistantReply(string responseBody, LlmProviderType provider)
    {
        try
        {
            using var doc = JsonDocument.Parse(responseBody);
            var root = doc.RootElement;

            if (provider == LlmProviderType.Ollama)
            {
                if (root.TryGetProperty("message", out var messageObj) &&
                    messageObj.TryGetProperty("content", out var contentProp))
                {
                    return contentProp.GetString() ?? string.Empty;
                }

                if (root.TryGetProperty("response", out var responseProp))
                {
                    return responseProp.GetString() ?? string.Empty;
                }
            }
            else
            {
                if (root.TryGetProperty("choices", out var choices) &&
                    choices.ValueKind == JsonValueKind.Array &&
                    choices.GetArrayLength() > 0)
                {
                    var first = choices[0];
                    if (first.TryGetProperty("message", out var messageObj) &&
                        messageObj.TryGetProperty("content", out var contentProp))
                    {
                        return contentProp.GetString() ?? string.Empty;
                    }
                }
            }

            throw new LlmServiceException(
                "LLM yanıtı beklenen JSON yapısında değil. Seçilen sağlayıcı ve uç nokta ayarlarını kontrol edin.",
                responseBody);
        }
        catch (JsonException ex)
        {
            throw new LlmServiceException(
                "Servisten gelen JSON yanıtı çözümlenemedi.",
                ex.Message,
                innerException: ex);
        }
    }

    private static void ValidateSettings(ChatSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.ModelName))
        {
            throw new LlmConfigurationException("Lütfen kullanılacak model adını seçin veya yazın.");
        }

        if (settings.Provider == LlmProviderType.Ollama)
        {
            if (string.IsNullOrWhiteSpace(settings.OllamaBaseUrl) ||
                !Uri.TryCreate(settings.OllamaBaseUrl, UriKind.Absolute, out _))
            {
                throw new LlmConfigurationException("Geçerli bir Ollama adresi girin (ör. http://localhost:11434).");
            }
        }
        else
        {
            if (string.IsNullOrWhiteSpace(settings.CloudApiEndpoint) ||
                !Uri.TryCreate(settings.CloudApiEndpoint, UriKind.Absolute, out _))
            {
                throw new LlmConfigurationException("Geçerli bir Bulut API uç noktası (URL) girin.");
            }

            if (string.IsNullOrWhiteSpace(settings.CloudApiKey))
            {
                throw new LlmConfigurationException(
                    "Bulut API kullanımı için API anahtarı gereklidir. " +
                    "'Servis & Bağlantı Ayarları' sekmesinden anahtarınızı girebilir veya LLM_API_KEY ortam değişkenini tanımlayabilirsiniz.");
            }
        }
    }

    private LlmConnectionException BuildConnectionException(string url, HttpRequestException ex)
    {
        if (_ayarlar.Provider == LlmProviderType.Ollama)
        {
            return new LlmConnectionException(
                $"Yerel Ollama servisine bağlanılamadı ({url}). " +
                "Ollama uygulamasının çalıştığından emin olun ('ollama serve') veya Ayarlar sekmesinden sunucu adresini kontrol edin.",
                ex.Message,
                ex);
        }

        return new LlmConnectionException(
            $"Bulut LLM servisine bağlanılamadı ({url}). İnternet bağlantınızı ve uç nokta adresini kontrol edin.",
            ex.Message,
            ex);
    }

    private LlmServiceException BuildHttpStatusException(HttpStatusCode statusCode, string responseBody)
    {
        string detail = ExtractErrorDetail(responseBody);

        string friendly = statusCode switch
        {
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                "Kimlik doğrulama başarısız (401/403). API anahtarınızı kontrol edin.",
            HttpStatusCode.NotFound when _ayarlar.Provider == LlmProviderType.Ollama =>
                $"Model bulunamadı: '{_ayarlar.ModelName}'. Terminalde 'ollama pull {_ayarlar.ModelName}' komutuyla indirebilir veya yüklü bir model seçebilirsiniz.",
            HttpStatusCode.NotFound =>
                "İstenen API uç noktası veya model bulunamadı (404).",
            HttpStatusCode.TooManyRequests =>
                "API istek sınırı aşıldı (429). Kısa bir süre sonra tekrar deneyin.",
            >= HttpStatusCode.InternalServerError =>
                $"LLM sunucusu geçici bir hata döndürdü ({(int)statusCode}).",
            _ =>
                $"LLM servisi hata döndürdü (HTTP {(int)statusCode})."
        };

        if (!string.IsNullOrWhiteSpace(detail))
        {
            friendly += $" Detay: {detail}";
        }

        return new LlmServiceException(friendly, responseBody, statusCode);
    }

    private static string ExtractErrorDetail(string responseBody)
    {
        if (string.IsNullOrWhiteSpace(responseBody))
        {
            return string.Empty;
        }

        try
        {
            using var doc = JsonDocument.Parse(responseBody);
            if (doc.RootElement.TryGetProperty("error", out var errorElem))
            {
                if (errorElem.ValueKind == JsonValueKind.String)
                {
                    return errorElem.GetString() ?? string.Empty;
                }

                if (errorElem.ValueKind == JsonValueKind.Object &&
                    errorElem.TryGetProperty("message", out var msgElem))
                {
                    return msgElem.GetString() ?? string.Empty;
                }
            }
        }
        catch
        {
            // JSON değilse ham metnin ilk kısmını döndür
        }

        return responseBody.Length > 180 ? responseBody[..180] + "..." : responseBody;
    }

    private static string CombineUrl(string baseUrl, string relativePath)
    {
        return $"{baseUrl.TrimEnd('/')}/{relativePath.TrimStart('/')}";
    }

    private static string TryFormatJson(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return string.Empty;
        }

        try
        {
            using var doc = JsonDocument.Parse(raw);
            return JsonSerializer.Serialize(doc.RootElement, JsonOptions);
        }
        catch
        {
            return raw;
        }
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _httpClient.Dispose();
        _disposed = true;
    }

    private sealed record ApiMessageDto(string Role, string Content);

    private sealed record OllamaOptionsDto(double Temperature);

    private sealed record OllamaChatRequestDto(
        string Model,
        List<ApiMessageDto> Messages,
        bool Stream,
        OllamaOptionsDto Options);

    private sealed record OpenAiChatRequestDto(
        string Model,
        List<ApiMessageDto> Messages,
        double Temperature,
        bool Stream);
}
