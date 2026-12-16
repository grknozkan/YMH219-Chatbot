using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using ChatbotApp.Exceptions;
using ChatbotApp.Models;
using ChatbotApp.Services.Interfaces;

namespace ChatbotApp.Services;

/// <summary>
/// Sohbet geçmişini yapılandırılmış JSON olarak kaydetme/yükleme
/// ve okunabilir TXT dökümü olarak dışa aktarma işlemlerini yönetir.
/// </summary>
public sealed class ChatHistoryStorageService : IChatHistoryStorageService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task SaveAsJsonAsync(string filePath, ChatSessionDocument document, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ChatHistoryStorageException("Geçerli bir dosya yolu belirtilmelidir.");
        }

        try
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(document, JsonOptions);
            await File.WriteAllTextAsync(filePath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true), cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new ChatHistoryStorageException($"Sohbet geçmişi JSON olarak kaydedilemedi: {ex.Message}", ex);
        }
    }

    public async Task<ChatSessionDocument> LoadFromJsonAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            throw new ChatHistoryStorageException("Seçilen sohbet geçmişi dosyası bulunamadı.");
        }

        try
        {
            string json = await File.ReadAllTextAsync(filePath, Encoding.UTF8, cancellationToken);
            var document = JsonSerializer.Deserialize<ChatSessionDocument>(json, JsonOptions);

            if (document is null)
            {
                throw new ChatHistoryStorageException("Sohbet geçmişi dosyası boş veya geçersiz formatta.");
            }

            document.Messages ??= new List<ChatMessage>();
            return document;
        }
        catch (JsonException ex)
        {
            throw new ChatHistoryStorageException($"JSON dosyası çözümlenemedi. Geçerli bir sohbet kaydı seçin. ({ex.Message})", ex);
        }
        catch (ChatHistoryStorageException)
        {
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new ChatHistoryStorageException($"Sohbet geçmişi dosyası okunamadı: {ex.Message}", ex);
        }
    }

    public async Task ExportAsTextAsync(string filePath, ChatSessionDocument document, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ChatHistoryStorageException("Geçerli bir dosya yolu belirtilmelidir.");
        }

        try
        {
            var sb = new StringBuilder();
            sb.AppendLine("============================================================");
            sb.AppendLine("  YMH 219 — LLM Sohbet Botu Konuşma Dökümü");
            sb.AppendLine("============================================================");
            sb.AppendLine($"Kayıt Tarihi   : {document.SavedAt:dd.MM.yyyy HH:mm:ss}");
            sb.AppendLine($"Sağlayıcı      : {document.Provider}");
            sb.AppendLine($"Model          : {document.ModelName}");
            sb.AppendLine($"Mesaj Sayısı   : {document.Messages.Count}");
            if (!string.IsNullOrWhiteSpace(document.SystemPrompt))
            {
                sb.AppendLine($"Sistem Talimatı: {document.SystemPrompt}");
            }

            sb.AppendLine("------------------------------------------------------------");
            sb.AppendLine();

            foreach (var msg in document.Messages)
            {
                string meta = msg.Role == ChatRole.Assistant && !string.IsNullOrWhiteSpace(msg.ModelName)
                    ? $" ({msg.ModelName}{(msg.ResponseDurationMs.HasValue ? $", {msg.ResponseDurationMs.Value / 1000.0:0.00} sn" : string.Empty)})"
                    : string.Empty;

                sb.AppendLine($"[{msg.Timestamp:HH:mm:ss}] {msg.Role.ToDisplayName()}{meta}:");
                sb.AppendLine(msg.Content);
                sb.AppendLine();
            }

            await File.WriteAllTextAsync(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true), cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new ChatHistoryStorageException($"Sohbet dökümü TXT olarak dışa aktarılamadı: {ex.Message}", ex);
        }
    }
}
