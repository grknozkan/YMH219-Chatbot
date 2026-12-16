using ChatbotApp.Models;

namespace ChatbotApp.UI;

public static class UITheme
{
    public static readonly Color HeaderBackground = Color.FromArgb(24, 33, 49);
    public static readonly Color HeaderSubtext = Color.FromArgb(148, 163, 184);
    public static readonly Color PageBackground = Color.FromArgb(241, 245, 249);
    public static readonly Color SurfaceBackground = Color.White;
    public static readonly Color SidebarBackground = Color.FromArgb(248, 250, 252);
    public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);

    public static readonly Color PrimaryAccent = Color.FromArgb(37, 99, 235);
    public static readonly Color PrimaryAccentHover = Color.FromArgb(29, 78, 216);
    public static readonly Color SuccessColor = Color.FromArgb(16, 185, 129);
    public static readonly Color WarningColor = Color.FromArgb(245, 158, 11);
    public static readonly Color DangerColor = Color.FromArgb(220, 38, 38);
    public static readonly Color DangerLightBg = Color.FromArgb(254, 242, 242);
    public static readonly Color DangerBorder = Color.FromArgb(252, 165, 165);

    public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
    public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);
    public static readonly Color UserBubbleAccent = Color.FromArgb(37, 99, 235);
    public static readonly Color AssistantBubbleAccent = Color.FromArgb(5, 150, 105);
    public static readonly Color SystemBubbleAccent = Color.FromArgb(100, 116, 139);

    public static readonly Font TitleFont = new("Segoe UI", 14.5f, FontStyle.Bold);
    public static readonly Font SubtitleFont = new("Segoe UI", 9f, FontStyle.Regular);
    public static readonly Font SectionFont = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font BodyFont = new("Segoe UI", 9.5f, FontStyle.Regular);
    public static readonly Font ChatHeaderFont = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font ChatBodyFont = new("Segoe UI", 10f, FontStyle.Regular);
    public static readonly Font MonoFont = new("Cascadia Mono", 9f, FontStyle.Regular);
    public static readonly Font BadgeFont = new("Segoe UI", 8.5f, FontStyle.Bold);

    public static void StylePrimaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = PrimaryAccent;
        button.ForeColor = Color.White;
        button.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
    }

    public static void StyleSecondaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = BorderColor;
        button.FlatAppearance.BorderSize = 1;
        button.BackColor = Color.White;
        button.ForeColor = TextPrimary;
        button.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
        button.Cursor = Cursors.Hand;
    }

    public static void StyleDangerButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = DangerBorder;
        button.FlatAppearance.BorderSize = 1;
        button.BackColor = DangerLightBg;
        button.ForeColor = DangerColor;
        button.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
    }

    public static (string Text, Color BackColor, Color ForeColor) GetStatusBadgeStyle(AppStatus status) => status switch
    {
        AppStatus.Ready => ("● HAZIR", Color.FromArgb(30, 41, 59), Color.FromArgb(203, 213, 225)),
        AppStatus.Connecting => ("◌ BAĞLANIYOR...", Color.FromArgb(30, 58, 138), Color.FromArgb(191, 219, 254)),
        AppStatus.WaitingResponse => ("⏳ YANIT BEKLENİYOR", Color.FromArgb(120, 53, 15), Color.FromArgb(253, 230, 138)),
        AppStatus.Connected => ("✓ BAĞLANDI", Color.FromArgb(6, 78, 59), Color.FromArgb(167, 243, 208)),
        AppStatus.Error => ("✖ BAĞLANTI HATASI", Color.FromArgb(127, 29, 29), Color.FromArgb(254, 202, 202)),
        AppStatus.Cancelled => ("⏹ İPTAL EDİLDİ", Color.FromArgb(51, 65, 85), Color.FromArgb(226, 232, 240)),
        _ => ("● HAZIR", Color.FromArgb(30, 41, 59), Color.White)
    };
}
