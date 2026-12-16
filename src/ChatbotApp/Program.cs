using ChatbotApp.Forms;
using ChatbotApp.Services;

namespace ChatbotApp;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        var settingsStorage = new SettingsStorageService();
        var initialSettings = settingsStorage.LoadSettings();

        using var chatServisi = new ChatServisi(initialSettings);
        var historyStorage = new ChatHistoryStorageService();

        if (args.Length >= 2 && string.Equals(args[0], "--capture-screenshots", StringComparison.OrdinalIgnoreCase))
        {
            ScreenshotGenerator.CaptureAll(args[1], chatServisi, historyStorage, settingsStorage);
            return;
        }

        using var mainForm = new MainForm(chatServisi, historyStorage, settingsStorage);
        Application.Run(mainForm);
    }
}
