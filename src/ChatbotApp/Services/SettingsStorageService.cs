using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using ChatbotApp.Models;
using ChatbotApp.Services.Interfaces;

namespace ChatbotApp.Services;

/// <summary>
/// Uygulama ayarlarını yalnızca .gitignore ile hariç tutulan appsettings.local.json
/// dosyasından veya LLM_API_KEY ortam değişkeninden güvenli biçimde okur ve saklar.
/// </summary>
public sealed class SettingsStorageService : ISettingsStorageService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public string LocalSettingsPath { get; }

    public SettingsStorageService(string? baseDirectory = null)
    {
        string root = ResolveProjectRoot(baseDirectory ?? AppContext.BaseDirectory);
        LocalSettingsPath = Path.Combine(root, "appsettings.local.json");
    }

    public ChatSettings LoadSettings()
    {
        ChatSettings settings = new();

        if (File.Exists(LocalSettingsPath))
        {
            try
            {
                string json = File.ReadAllText(LocalSettingsPath, Encoding.UTF8);
                var loaded = JsonSerializer.Deserialize<ChatSettings>(json, JsonOptions);
                if (loaded is not null)
                {
                    settings = loaded;
                }
            }
            catch
            {
                // Bozuk yerel ayar dosyası uygulamayı çökertmemeli; varsayılanlarla devam et
            }
        }

        string? envApiKey = Environment.GetEnvironmentVariable("LLM_API_KEY");
        if (string.IsNullOrWhiteSpace(settings.CloudApiKey) && !string.IsNullOrWhiteSpace(envApiKey))
        {
            settings.CloudApiKey = envApiKey.Trim();
        }

        return settings;
    }

    public void SaveSettings(ChatSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        string? dir = Path.GetDirectoryName(LocalSettingsPath);
        if (!string.IsNullOrWhiteSpace(dir))
        {
            Directory.CreateDirectory(dir);
        }

        string json = JsonSerializer.Serialize(settings, JsonOptions);
        File.WriteAllText(LocalSettingsPath, json, Encoding.UTF8);
    }

    private static string ResolveProjectRoot(string startDir)
    {
        var current = new DirectoryInfo(startDir);
        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "YMH219-Chatbot.sln")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        return startDir;
    }
}
