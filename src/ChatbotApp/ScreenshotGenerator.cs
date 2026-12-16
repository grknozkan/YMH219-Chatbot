using System.Drawing.Imaging;
using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using ChatbotApp.Forms;
using ChatbotApp.Models;
using ChatbotApp.Services;
using ChatbotApp.Services.Interfaces;

namespace ChatbotApp;

/// <summary>
/// Uygulamanın gerçek Windows Forms arayüzü üzerinden README dokümantasyonu için
/// ekran görüntülerini üretir. Canlı Ollama erişilemezse bellek içi Ollama JSON
/// yanıt işleyicisi ile aynı ChatServisi akışını doğrular.
/// </summary>
internal static class ScreenshotGenerator
{
    public static void CaptureAll(
        string outputDirectory,
        IChatServisi liveChatServisi,
        IChatHistoryStorageService historyStorage,
        ISettingsStorageService settingsStorage)
    {
        Directory.CreateDirectory(outputDirectory);

        bool liveOllamaAvailable = IsLiveOllamaReachable(liveChatServisi);
        IChatServisi activeService = liveChatServisi;
        ChatServisi? simulatedService = null;

        if (!liveOllamaAvailable)
        {
            var settings = liveChatServisi.Ayarlar;
            settings.Provider = LlmProviderType.Ollama;
            settings.ModelName = "qwen2.5:latest";
            simulatedService = new ChatServisi(settings, new HttpClient(new InMemoryOllamaDemoHandler()));
            activeService = simulatedService;
        }

        try
        {
            using var form = new MainForm(activeService, historyStorage, settingsStorage);
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(40, 40);
            form.Size = new Size(1220, 790);

            form.Shown += async (_, _) =>
            {
                try
                {
                    await Task.Delay(450);
                    await form.RefreshModelsAsync(showUserFeedback: false);
                    await Task.Delay(250);

                    // Tur 1: Bağlam başlatma sorusu
                    await form.SendProgrammaticMessageAsync(
                        "Merhaba, ben Gürkan. C# dilinde kapsülleme (encapsulation) neden önemlidir? 2 kısa cümleyle açıklar mısın?");
                    await Task.Delay(300);

                    // Tur 2: Önceki mesajın bağlamını test eden takip sorusu
                    await form.SendProgrammaticMessageAsync(
                        "Adımı hatırlıyor musun ve az önce anlattığın kavrama ChatServisi üzerinden 1 cümlelik örnek verebilir misin?");
                    await Task.Delay(350);

                    // 1. Ekran Görüntüsü: Çok turlu bağlamlı sohbet
                    form.SelectTabForCapture(0);
                    SaveFormBitmap(form, Path.Combine(outputDirectory, "01_chat_context_conversation.png"));

                    // 2. Ekran Görüntüsü: Servis ayarları ve canlı System.Text.Json POST inceleyici
                    form.SelectTabForCapture(1);
                    await Task.Delay(200);
                    SaveFormBitmap(form, Path.Combine(outputDirectory, "02_settings_json_inspector.png"));

                    // 3. Ekran Görüntüsü: Mimari ve Öğrenci Bilgisi sekmesi
                    form.SelectTabForCapture(2);
                    await Task.Delay(200);
                    SaveFormBitmap(form, Path.Combine(outputDirectory, "03_about_architecture.png"));

                    // 4. Ekran Görüntüsü: Erişilemeyen sunucu hata yönetimi testi
                    HttpMessageHandler? errorHandler = liveOllamaAvailable ? null : new SimulatedConnectionRefusedHandler();
                    await form.RunUnreachableServiceTestAsync(errorHandler);
                    await Task.Delay(250);
                    form.SelectTabForCapture(0);
                    SaveFormBitmap(form, Path.Combine(outputDirectory, "04_error_handling_demo.png"));
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Ekran görüntüsü alma hatası: {ex}");
                }
                finally
                {
                    form.Close();
                }
            };

            Application.Run(form);
        }
        finally
        {
            simulatedService?.Dispose();
        }
    }

    private static bool IsLiveOllamaReachable(IChatServisi service)
    {
        try
        {
            var models = service.GetAvailableModelsAsync().GetAwaiter().GetResult();
            return models.Count > 0;
        }
        catch
        {
            return false;
        }
    }

    private static void SaveFormBitmap(Form form, string filePath)
    {
        form.Refresh();
        Application.DoEvents();

        using var bitmap = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
        bitmap.Save(filePath, ImageFormat.Png);
    }

    private sealed class InMemoryOllamaDemoHandler : HttpMessageHandler
    {
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Method == HttpMethod.Get && request.RequestUri?.AbsolutePath.EndsWith("/api/tags", StringComparison.OrdinalIgnoreCase) == true)
            {
                const string tagsJson = """
                {
                  "models": [
                    { "name": "qwen2.5:latest" },
                    { "name": "llama3:latest" },
                    { "name": "phi3:latest" }
                  ]
                }
                """;
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(tagsJson, Encoding.UTF8, "application/json")
                };
            }

            string body = request.Content is not null
                ? await request.Content.ReadAsStringAsync(cancellationToken)
                : string.Empty;

            using var doc = JsonDocument.Parse(body);
            var messages = doc.RootElement.GetProperty("messages");
            int count = messages.GetArrayLength();
            string lastUser = messages[count - 1].GetProperty("content").GetString() ?? string.Empty;

            await Task.Delay(180, cancellationToken);

            string reply = count <= 2
                ? "Merhaba Gürkan! Kapsülleme (encapsulation), bir sınıfın iç verilerini private alanlarla gizleyip yalnızca kontrollü metotlar veya özellikler üzerinden erişim sunarak kodun güvenliğini ve bakım kolaylığını sağlar. Böylece bir bileşenin iç yapısı değiştiğinde, onu kullanan diğer sınıflar etkilenmez."
                : "Elbette hatırlıyorum, adın Gürkan! Örneğin ChatServisi sınıfı, HttpClient nesnesini ve konuşma geçmişi listesini (_konusmaGecmisi) private olarak gizleyip arayüze yalnızca SendMessageAsync gibi güvenli metotlar sunarak kapsülleme ilkesini uygular.";

            var responsePayload = new
            {
                model = "qwen2.5:latest",
                created_at = DateTime.UtcNow.ToString("O"),
                message = new
                {
                    role = "assistant",
                    content = reply
                },
                done = true,
                total_duration = 842_000_000L
            };

            string responseJson = JsonSerializer.Serialize(responsePayload, SerializerOptions);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            };
        }
    }

    private sealed class SimulatedConnectionRefusedHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            throw new HttpRequestException("Hedef makine etkin olarak reddettiğinden bağlantı kurulamadı. (localhost:19999)");
        }
    }
}
