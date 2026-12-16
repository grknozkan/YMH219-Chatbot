using System.Drawing.Imaging;
using ChatbotApp.Forms;
using ChatbotApp.Services.Interfaces;

namespace ChatbotApp;

/// <summary>
/// Uygulamanın gerçek çalışma anındaki ekran görüntülerini README dokümantasyonu için üretir.
/// </summary>
internal static class ScreenshotGenerator
{
    public static void CaptureAll(
        string outputDirectory,
        IChatServisi chatServisi,
        IChatHistoryStorageService historyStorage,
        ISettingsStorageService settingsStorage)
    {
        Directory.CreateDirectory(outputDirectory);

        using var form = new MainForm(chatServisi, historyStorage, settingsStorage);
        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(40, 40);
        form.Size = new Size(1220, 790);

        form.Shown += async (_, _) =>
        {
            try
            {
                await Task.Delay(500);
                await form.RefreshModelsAsync(showUserFeedback: false);
                await Task.Delay(300);

                // Tur 1: Bağlam başlatma sorusu (gerçek Ollama isteği)
                await form.SendProgrammaticMessageAsync(
                    "Merhaba, ben Gürkan. C# dilinde kapsülleme (encapsulation) neden önemlidir? 2 kısa cümleyle açıklar mısın?");
                await Task.Delay(350);

                // Tur 2: Önceki mesajın bağlamını test eden takip sorusu
                await form.SendProgrammaticMessageAsync(
                    "Adımı hatırlıyor musun ve az önce anlattığın kavrama ChatServisi üzerinden 1 cümlelik örnek verebilir misin?");
                await Task.Delay(450);

                // 1. Ekran Görüntüsü: Canlı bağlamlı sohbet
                form.SelectTabForCapture(0);
                SaveFormBitmap(form, Path.Combine(outputDirectory, "01_chat_context_conversation.png"));

                // 2. Ekran Görüntüsü: Servis ayarları ve canlı System.Text.Json POST inceleyici
                form.SelectTabForCapture(1);
                await Task.Delay(250);
                SaveFormBitmap(form, Path.Combine(outputDirectory, "02_settings_json_inspector.png"));

                // 3. Ekran Görüntüsü: Mimari ve Öğrenci Bilgisi sekmesi
                form.SelectTabForCapture(2);
                await Task.Delay(250);
                SaveFormBitmap(form, Path.Combine(outputDirectory, "03_about_architecture.png"));

                // 4. Ekran Görüntüsü: Erişilemeyen sunucu hata yönetimi testi
                await form.RunUnreachableServiceTestAsync();
                await Task.Delay(300);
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

    private static void SaveFormBitmap(Form form, string filePath)
    {
        form.Refresh();
        Application.DoEvents();

        using var bitmap = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
        bitmap.Save(filePath, ImageFormat.Png);
    }
}
