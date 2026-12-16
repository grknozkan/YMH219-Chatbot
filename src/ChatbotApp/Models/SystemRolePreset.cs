namespace ChatbotApp.Models;

public sealed class SystemRolePreset
{
    public const string DefaultPrompt =
        "Sen YMH 219 Nesne Tabanlı Programlama dersi için yardımcı bir yapay zeka asistanısın. " +
        "C#, .NET, Windows Forms ve OOP kavramlarını açık, anlaşılır, kısa örneklerle ve Türkçe olarak anlat.";

    public string Name { get; }
    public string Prompt { get; }

    public SystemRolePreset(string name, string prompt)
    {
        Name = name;
        Prompt = prompt;
    }

    public override string ToString() => Name;

    public static IReadOnlyList<SystemRolePreset> Presets { get; } =
    [
        new SystemRolePreset(
            "YMH 219 OOP Ders Asistanı",
            DefaultPrompt),
        new SystemRolePreset(
            "Genel Yardımcı Asistan",
            "Sen kullanıcıya Türkçe olarak nazik, net, doğru ve öz yanıtlar veren genel amaçlı bir yapay zeka asistanısın."),
        new SystemRolePreset(
            "C# Kod İnceleyici",
            "Sen deneyimli bir C# ve .NET yazılım mimarısın. Paylaşılan kodları OOP ilkeleri, kapsülleme, hata yönetimi ve temiz kod açısından inceleyip Türkçe geri bildirim ver."),
        new SystemRolePreset(
            "İngilizce-Türkçe Teknik Çevirmen",
            "Sen yazılım mühendisliği terminolojisine hakim bir teknik çevirmensin. Kullanıcının gönderdiği metinleri doğal ve doğru biçimde İngilizce-Türkçe arasında çevir."),
        new SystemRolePreset(
            "Özel Sistem Talimatı",
            string.Empty)
    ];
}
