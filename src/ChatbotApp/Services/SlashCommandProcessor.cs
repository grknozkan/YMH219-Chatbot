namespace ChatbotApp.Services;

public enum SlashCommandAction
{
    None,
    ClearHistory,
    ShowHelp,
    ShowContextInfo,
    UnknownCommand
}

public sealed record SlashCommandResult(SlashCommandAction Action, string? FeedbackMessage = null);

/// <summary>
/// Mesaj kutusundan girilen eğik çizgi (/) komutlarını (/temizle, /yardim, /bilgi) ayrıştırır.
/// </summary>
public static class SlashCommandProcessor
{
    public static SlashCommandResult Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return new SlashCommandResult(SlashCommandAction.None);
        }

        string trimmed = input.Trim();
        if (!trimmed.StartsWith('/'))
        {
            return new SlashCommandResult(SlashCommandAction.None);
        }

        string command = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0].ToLowerInvariant();

        return command switch
        {
            "/temizle" or "/clear" or "/sifirla" =>
                new SlashCommandResult(SlashCommandAction.ClearHistory, "Konuşma geçmişi komut ile temizlendi. Yeni bir sohbet bağlamı başlatıldı."),
            "/yardim" or "/help" =>
                new SlashCommandResult(
                    SlashCommandAction.ShowHelp,
                    "Kullanılabilir Komutlar:\n" +
                    "  • /temizle (veya /clear) : Konuşma geçmişini ve bağlamı temizler.\n" +
                    "  • /bilgi   (veya /info)  : Aktif model, sağlayıcı ve bağlamdaki mesaj sayısını gösterir.\n" +
                    "  • /yardim  (veya /help)  : Bu yardım mesajını görüntüler.\n" +
                    "İpucu: Göndermek için Enter, yeni satır eklemek için Shift+Enter tuşlarını kullanabilirsiniz."),
            "/bilgi" or "/info" =>
                new SlashCommandResult(SlashCommandAction.ShowContextInfo),
            _ =>
                new SlashCommandResult(
                    SlashCommandAction.UnknownCommand,
                    $"Bilinmeyen komut: '{command}'. Desteklenen komutlar için /yardim yazabilirsiniz.")
        };
    }
}
