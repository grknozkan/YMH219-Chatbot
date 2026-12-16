using ChatbotApp.UI;

namespace ChatbotApp.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    // Header
    private Panel _headerPanel = null!;
    private Label _lblAppTitle = null!;
    private Label _lblAppSubtitle = null!;
    private FlowLayoutPanel _headerBadgePanel = null!;
    private Label _lblStatusBadge = null!;
    private Label _lblModelBadge = null!;

    // StatusStrip
    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _statusLabel = null!;
    private ToolStripStatusLabel _statusContextLabel = null!;
    private ToolStripStatusLabel _statusDurationLabel = null!;

    // Tabs
    private TabControl _mainTabs = null!;
    private TabPage _tabChat = null!;
    private TabPage _tabSettings = null!;
    private TabPage _tabAbout = null!;

    // Chat Tab - Sidebar
    private ComboBox _cmbProvider = null!;
    private ComboBox _cmbModel = null!;
    private Button _btnRefreshModels = null!;
    private Button _btnTestConnection = null!;
    private ComboBox _cmbRolePreset = null!;
    private TextBox _txtSystemPrompt = null!;
    private Button _btnApplySystemPrompt = null!;
    private Label _lblContextSummary = null!;
    private Button _btnSaveJson = null!;
    private Button _btnLoadJson = null!;
    private Button _btnExportTxt = null!;
    private Button _btnClearChat = null!;

    // Chat Tab - Workspace
    private Panel _errorBannerPanel = null!;
    private Label _lblErrorBanner = null!;
    private Button _btnCloseError = null!;
    private RichTextBox _rtbChat = null!;
    private TextBox _txtMessageInput = null!;
    private Button _btnSend = null!;
    private Button _btnCancel = null!;

    // Settings Tab
    private TextBox _txtOllamaUrl = null!;
    private TextBox _txtCloudEndpoint = null!;
    private TextBox _txtCloudApiKey = null!;
    private CheckBox _chkShowApiKey = null!;
    private NumericUpDown _numTemperature = null!;
    private NumericUpDown _numTimeoutSeconds = null!;
    private NumericUpDown _numMaxContext = null!;
    private Button _btnSaveSettings = null!;
    private Button _btnResetSettings = null!;
    private Button _btnSimulateError = null!;
    private RichTextBox _rtbLastRequestJson = null!;
    private RichTextBox _rtbLastResponseJson = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _activeRequestCts?.Dispose();
            _chatServisi.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        Text = "YMH219 — LLM Sohbet Botu (Chatbot Studio)";
        ClientSize = new Size(1180, 760);
        MinimumSize = new Size(980, 640);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = UITheme.PageBackground;
        Font = UITheme.BodyFont;

        BuildHeader();
        BuildStatusStrip();
        BuildTabs();

        // Dock sıralaması: Fill en önce, Top ve Bottom sonra eklenir
        Controls.Add(_mainTabs);
        Controls.Add(_headerPanel);
        Controls.Add(_statusStrip);

        ResumeLayout(false);
        PerformLayout();
    }

    private void BuildHeader()
    {
        _headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = UITheme.HeaderBackground,
            Padding = new Padding(18, 10, 18, 10)
        };

        var titlePanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 620,
            BackColor = Color.Transparent
        };

        _lblAppTitle = new Label
        {
            Text = "YMH219 — LLM Sohbet Botu",
            Font = UITheme.TitleFont,
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(0, 2)
        };

        _lblAppSubtitle = new Label
        {
            Text = "Nesne Tabanlı Programlama (YMH 219) · Ollama & OpenAI-Uyumlu API İstemcisi",
            Font = UITheme.SubtitleFont,
            ForeColor = UITheme.HeaderSubtext,
            AutoSize = true,
            Location = new Point(2, 30)
        };

        titlePanel.Controls.Add(_lblAppTitle);
        titlePanel.Controls.Add(_lblAppSubtitle);

        _headerBadgePanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 12, 0, 0)
        };

        _lblStatusBadge = new Label
        {
            Text = "● HAZIR",
            Font = UITheme.BadgeFont,
            ForeColor = Color.FromArgb(203, 213, 225),
            BackColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Padding = new Padding(12, 5, 12, 5),
            Margin = new Padding(8, 0, 0, 0)
        };

        _lblModelBadge = new Label
        {
            Text = "Model: qwen2.5:latest",
            Font = UITheme.BadgeFont,
            ForeColor = Color.FromArgb(226, 232, 240),
            BackColor = Color.FromArgb(51, 65, 85),
            AutoSize = true,
            Padding = new Padding(10, 5, 10, 5),
            Margin = new Padding(0)
        };

        _headerBadgePanel.Controls.Add(_lblStatusBadge);
        _headerBadgePanel.Controls.Add(_lblModelBadge);

        _headerPanel.Controls.Add(_headerBadgePanel);
        _headerPanel.Controls.Add(titlePanel);
    }

    private void BuildStatusStrip()
    {
        _statusStrip = new StatusStrip
        {
            BackColor = Color.White,
            SizingGrip = false
        };

        _statusLabel = new ToolStripStatusLabel
        {
            Text = "Hazır — Mesaj yazıp Enter tuşuna basabilirsiniz.",
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = UITheme.TextSecondary
        };

        _statusContextLabel = new ToolStripStatusLabel
        {
            Text = "Bağlam: 0 mesaj",
            BorderSides = ToolStripStatusLabelBorderSides.Left,
            Padding = new Padding(10, 0, 10, 0),
            ForeColor = UITheme.TextPrimary
        };

        _statusDurationLabel = new ToolStripStatusLabel
        {
            Text = "Son yanıt: —",
            BorderSides = ToolStripStatusLabelBorderSides.Left,
            Padding = new Padding(10, 0, 10, 0),
            ForeColor = UITheme.TextSecondary
        };

        _statusStrip.Items.AddRange(new ToolStripItem[]
        {
            _statusLabel,
            _statusContextLabel,
            _statusDurationLabel
        });
    }

    private void BuildTabs()
    {
        _mainTabs = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
            Padding = new Point(14, 6)
        };

        _tabChat = new TabPage("💬 Sohbet")
        {
            BackColor = UITheme.PageBackground,
            Padding = new Padding(10)
        };

        _tabSettings = new TabPage("⚙ Servis & Bağlantı Ayarları")
        {
            BackColor = UITheme.PageBackground,
            Padding = new Padding(12)
        };

        _tabAbout = new TabPage("ℹ Mimari & Öğrenci Bilgisi")
        {
            BackColor = UITheme.PageBackground,
            Padding = new Padding(14)
        };

        BuildChatTab();
        BuildSettingsTab();
        BuildAboutTab();

        _mainTabs.TabPages.Add(_tabChat);
        _mainTabs.TabPages.Add(_tabSettings);
        _mainTabs.TabPages.Add(_tabAbout);
    }

    private void BuildChatTab()
    {
        var rootLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UITheme.PageBackground
        };
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 325));
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // SOL KENAR ÇUBUĞU
        var sidebarScroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = UITheme.SidebarBackground,
            Padding = new Padding(8, 8, 10, 8),
            Margin = new Padding(0, 0, 10, 0),
            BorderStyle = BorderStyle.FixedSingle
        };

        var sidebarStack = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        sidebarStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // Kart 1: Sağlayıcı ve Model
        var grpModel = new GroupBox
        {
            Text = "Sağlayıcı ve Model",
            Font = UITheme.SectionFont,
            ForeColor = UITheme.TextPrimary,
            Dock = DockStyle.Fill,
            Height = 178,
            Padding = new Padding(10, 8, 10, 8),
            Margin = new Padding(0, 0, 0, 10)
        };

        var modelLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5
        };
        modelLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        modelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        modelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        modelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        modelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        modelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

        var lblProvider = new Label { Text = "LLM Sağlayıcısı:", Font = UITheme.SubtitleFont, ForeColor = UITheme.TextSecondary, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
        _cmbProvider = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = UITheme.BodyFont };
        _cmbProvider.Items.AddRange(new object[]
        {
            "Ollama (Yerel - Ücretsiz)",
            "OpenAI-Uyumlu Bulut API"
        });

        var lblModel = new Label { Text = "Kullanılacak Model:", Font = UITheme.SubtitleFont, ForeColor = UITheme.TextSecondary, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };

        var modelRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
        modelRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        modelRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36));

        _cmbModel = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown, Font = UITheme.BodyFont, Margin = new Padding(0, 2, 4, 0) };
        _btnRefreshModels = new Button { Text = "↻", Dock = DockStyle.Fill, Margin = new Padding(0, 1, 0, 2) };
        UITheme.StyleSecondaryButton(_btnRefreshModels);

        modelRow.Controls.Add(_cmbModel, 0, 0);
        modelRow.Controls.Add(_btnRefreshModels, 1, 0);

        _btnTestConnection = new Button { Text = "🔌 Bağlantıyı Test Et", Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 0) };
        UITheme.StyleSecondaryButton(_btnTestConnection);

        modelLayout.Controls.Add(lblProvider, 0, 0);
        modelLayout.Controls.Add(_cmbProvider, 0, 1);
        modelLayout.Controls.Add(lblModel, 0, 2);
        modelLayout.Controls.Add(modelRow, 0, 3);
        modelLayout.Controls.Add(_btnTestConnection, 0, 4);
        grpModel.Controls.Add(modelLayout);

        // Kart 2: Sistem Talimatı (Rol)
        var grpRole = new GroupBox
        {
            Text = "Sistem Talimatı (Bot Rolü)",
            Font = UITheme.SectionFont,
            ForeColor = UITheme.TextPrimary,
            Dock = DockStyle.Fill,
            Height = 205,
            Padding = new Padding(10, 8, 10, 8),
            Margin = new Padding(0, 0, 0, 10)
        };

        var roleLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4
        };
        roleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        roleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        roleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        roleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        roleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

        var lblPreset = new Label { Text = "Hazır Rol Şablonu:", Font = UITheme.SubtitleFont, ForeColor = UITheme.TextSecondary, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
        _cmbRolePreset = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = UITheme.BodyFont };

        _txtSystemPrompt = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 8.8f),
            BackColor = Color.White,
            Margin = new Padding(0, 4, 0, 4)
        };

        _btnApplySystemPrompt = new Button { Text = "✓ Sistem Talimatını Uygula", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 0) };
        UITheme.StyleSecondaryButton(_btnApplySystemPrompt);

        roleLayout.Controls.Add(lblPreset, 0, 0);
        roleLayout.Controls.Add(_cmbRolePreset, 0, 1);
        roleLayout.Controls.Add(_txtSystemPrompt, 0, 2);
        roleLayout.Controls.Add(_btnApplySystemPrompt, 0, 3);
        grpRole.Controls.Add(roleLayout);

        // Kart 3: Sohbet Geçmişi
        var grpHistory = new GroupBox
        {
            Text = "Sohbet Geçmişi ve Bağlam",
            Font = UITheme.SectionFont,
            ForeColor = UITheme.TextPrimary,
            Dock = DockStyle.Fill,
            Height = 172,
            Padding = new Padding(10, 8, 10, 8),
            Margin = new Padding(0)
        };

        var historyLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4
        };
        historyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        _lblContextSummary = new Label
        {
            Text = "Bağlam: 0 mesaj (0 soru-cevap turu)",
            Font = UITheme.SubtitleFont,
            ForeColor = UITheme.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _btnSaveJson = new Button { Text = "💾 Geçmişi Kaydet (JSON)", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
        UITheme.StyleSecondaryButton(_btnSaveJson);

        _btnLoadJson = new Button { Text = "📂 Geçmişi Yükle (JSON)", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2) };
        UITheme.StyleSecondaryButton(_btnLoadJson);

        var bottomActions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 3, 0, 0) };
        bottomActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        bottomActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        _btnExportTxt = new Button { Text = "📄 TXT Aktar", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 3, 0) };
        UITheme.StyleSecondaryButton(_btnExportTxt);

        _btnClearChat = new Button { Text = "🧹 Temizle", Dock = DockStyle.Fill, Margin = new Padding(3, 0, 0, 0) };
        UITheme.StyleDangerButton(_btnClearChat);

        bottomActions.Controls.Add(_btnExportTxt, 0, 0);
        bottomActions.Controls.Add(_btnClearChat, 1, 0);

        historyLayout.Controls.Add(_lblContextSummary, 0, 0);
        historyLayout.Controls.Add(_btnSaveJson, 0, 1);
        historyLayout.Controls.Add(_btnLoadJson, 0, 2);
        historyLayout.Controls.Add(bottomActions, 0, 3);
        grpHistory.Controls.Add(historyLayout);

        sidebarStack.Controls.Add(grpModel, 0, 0);
        sidebarStack.Controls.Add(grpRole, 0, 1);
        sidebarStack.Controls.Add(grpHistory, 0, 2);
        sidebarScroll.Controls.Add(sidebarStack);

        // SAĞ SOHBET ALANI
        var chatWorkspace = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = UITheme.PageBackground
        };
        chatWorkspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        chatWorkspace.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        chatWorkspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        chatWorkspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 114));

        // Hata Uyarı Bandı
        _errorBannerPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Height = 52,
            BackColor = UITheme.DangerLightBg,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(12, 6, 8, 6),
            Margin = new Padding(0, 0, 0, 8),
            Visible = false
        };

        _lblErrorBanner = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = UITheme.DangerColor,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        _btnCloseError = new Button
        {
            Text = "✕",
            Dock = DockStyle.Right,
            Width = 30,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = UITheme.DangerColor,
            Cursor = Cursors.Hand
        };
        _btnCloseError.FlatAppearance.BorderSize = 0;

        _errorBannerPanel.Controls.Add(_lblErrorBanner);
        _errorBannerPanel.Controls.Add(_btnCloseError);

        // Sohbet Akışı Kartı
        var transcriptCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UITheme.SurfaceBackground,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(12, 10, 12, 10),
            Margin = new Padding(0, 0, 0, 8)
        };

        _rtbChat = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = UITheme.SurfaceBackground,
            ForeColor = UITheme.TextPrimary,
            Font = UITheme.ChatBodyFont,
            DetectUrls = true,
            ScrollBars = RichTextBoxScrollBars.Vertical
        };

        transcriptCard.Controls.Add(_rtbChat);

        // Mesaj Yazma Kutusu
        var composerCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UITheme.SurfaceBackground,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(10, 6, 10, 8),
            Margin = new Padding(0)
        };

        var composerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2
        };
        composerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        composerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128));
        composerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        composerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var lblComposerHint = new Label
        {
            Text = "Gönder: Enter  ·  Yeni satır: Shift+Enter  ·  Komutlar: /temizle, /bilgi, /yardim",
            Font = new Font("Segoe UI", 8.2f),
            ForeColor = UITheme.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        composerLayout.SetColumnSpan(lblComposerHint, 2);

        _txtMessageInput = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 10f),
            PlaceholderText = "Mesajınızı buraya yazın... (ör. 'Kapsülleme nedir?' veya '/temizle')",
            Margin = new Padding(0, 4, 8, 0)
        };

        var sendButtonsLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0, 4, 0, 0)
        };
        sendButtonsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sendButtonsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        sendButtonsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));

        _btnSend = new Button
        {
            Text = "➤ Gönder",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 4)
        };
        UITheme.StylePrimaryButton(_btnSend);

        _btnCancel = new Button
        {
            Text = "⏹ İptal",
            Dock = DockStyle.Fill,
            Enabled = false,
            Margin = new Padding(0)
        };
        UITheme.StyleSecondaryButton(_btnCancel);

        sendButtonsLayout.Controls.Add(_btnSend, 0, 0);
        sendButtonsLayout.Controls.Add(_btnCancel, 0, 1);

        composerLayout.Controls.Add(lblComposerHint, 0, 0);
        composerLayout.Controls.Add(_txtMessageInput, 0, 1);
        composerLayout.Controls.Add(sendButtonsLayout, 1, 1);
        composerCard.Controls.Add(composerLayout);

        chatWorkspace.Controls.Add(_errorBannerPanel, 0, 0);
        chatWorkspace.Controls.Add(transcriptCard, 0, 1);
        chatWorkspace.Controls.Add(composerCard, 0, 2);

        rootLayout.Controls.Add(sidebarScroll, 0, 0);
        rootLayout.Controls.Add(chatWorkspace, 1, 0);
        _tabChat.Controls.Add(rootLayout);
    }

    private void BuildSettingsTab()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UITheme.PageBackground
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        // Sol: Bağlantı Ayarları
        var grpConn = new GroupBox
        {
            Text = "Servis, Model Parametreleri ve Güvenlik Ayarları",
            Font = UITheme.SectionFont,
            ForeColor = UITheme.TextPrimary,
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(14),
            Margin = new Padding(0, 0, 8, 0)
        };

        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 9
        };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Label MakeLabel(string text) => new()
        {
            Text = text,
            Font = UITheme.BodyFont,
            ForeColor = UITheme.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _txtOllamaUrl = new TextBox { Dock = DockStyle.Fill, Font = UITheme.BodyFont, Margin = new Padding(0, 5, 0, 5) };
        _txtCloudEndpoint = new TextBox { Dock = DockStyle.Fill, Font = UITheme.BodyFont, Margin = new Padding(0, 5, 0, 5) };
        _txtCloudApiKey = new TextBox { Dock = DockStyle.Fill, Font = UITheme.BodyFont, UseSystemPasswordChar = true, PlaceholderText = "Yalnızca Bulut API için (opsiyonel)", Margin = new Padding(0, 5, 0, 5) };
        _chkShowApiKey = new CheckBox { Text = "API anahtarını göster", Font = UITheme.SubtitleFont, ForeColor = UITheme.TextSecondary, AutoSize = true };

        _numTemperature = new NumericUpDown
        {
            DecimalPlaces = 2,
            Increment = 0.1m,
            Minimum = 0.0m,
            Maximum = 1.5m,
            Value = 0.7m,
            Width = 110,
            Font = UITheme.BodyFont,
            Margin = new Padding(0, 5, 0, 5)
        };

        _numTimeoutSeconds = new NumericUpDown
        {
            Minimum = 10,
            Maximum = 300,
            Value = 120,
            Width = 110,
            Font = UITheme.BodyFont,
            Margin = new Padding(0, 5, 0, 5)
        };

        _numMaxContext = new NumericUpDown
        {
            Minimum = 4,
            Maximum = 100,
            Value = 40,
            Width = 110,
            Font = UITheme.BodyFont,
            Margin = new Padding(0, 5, 0, 5)
        };

        var securityNote = new Label
        {
            Text = "🔒 Güvenlik Politikası: Varsayılan olarak yerel ve ücretsiz Ollama kullanılır (API anahtarı gerekmez). Bulut API anahtarı girerseniz yalnızca .gitignore ile dışarıda bırakılan 'appsettings.local.json' dosyasına veya belleğe yazılır; kaynak koda asla gömülmez.",
            Font = new Font("Segoe UI", 8.6f),
            ForeColor = Color.FromArgb(30, 64, 175),
            BackColor = Color.FromArgb(239, 246, 255),
            Dock = DockStyle.Fill,
            Padding = new Padding(10, 8, 10, 8),
            Margin = new Padding(0, 6, 0, 8)
        };
        form.SetColumnSpan(securityNote, 2);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Padding = new Padding(0, 6, 0, 0)
        };
        form.SetColumnSpan(buttonPanel, 2);

        _btnSaveSettings = new Button { Text = "💾 Ayarları Uygula ve Kaydet", Width = 205, Height = 36, Margin = new Padding(0, 0, 8, 8) };
        UITheme.StylePrimaryButton(_btnSaveSettings);

        _btnResetSettings = new Button { Text = "🔄 Varsayılana Dön", Width = 148, Height = 36, Margin = new Padding(0, 0, 8, 8) };
        UITheme.StyleSecondaryButton(_btnResetSettings);

        _btnSimulateError = new Button { Text = "🧪 Hata Yönetimi Testi", Width = 175, Height = 36, Margin = new Padding(0, 0, 0, 8) };
        UITheme.StyleDangerButton(_btnSimulateError);

        buttonPanel.Controls.AddRange(new Control[] { _btnSaveSettings, _btnResetSettings, _btnSimulateError });

        form.Controls.Add(MakeLabel("Ollama Sunucu Adresi:"), 0, 0);
        form.Controls.Add(_txtOllamaUrl, 1, 0);
        form.Controls.Add(MakeLabel("Bulut API Uç Noktası:"), 0, 1);
        form.Controls.Add(_txtCloudEndpoint, 1, 1);
        form.Controls.Add(MakeLabel("Bulut API Anahtarı:"), 0, 2);
        form.Controls.Add(_txtCloudApiKey, 1, 2);
        form.Controls.Add(_chkShowApiKey, 1, 3);
        form.Controls.Add(MakeLabel("Yaratıcılık (Temperature):"), 0, 4);
        form.Controls.Add(_numTemperature, 1, 4);
        form.Controls.Add(MakeLabel("Zaman Aşımı (Saniye):"), 0, 5);
        form.Controls.Add(_numTimeoutSeconds, 1, 5);
        form.Controls.Add(MakeLabel("Maks. Bağlam Mesajı:"), 0, 6);
        form.Controls.Add(_numMaxContext, 1, 6);
        form.Controls.Add(securityNote, 0, 7);
        form.Controls.Add(buttonPanel, 0, 8);

        grpConn.Controls.Add(form);

        // Sağ: Canlı JSON Önizleyici
        var grpInspector = new GroupBox
        {
            Text = "HTTP POST JSON İstek ve Yanıt İnceleyici (System.Text.Json)",
            Font = UITheme.SectionFont,
            ForeColor = UITheme.TextPrimary,
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(8, 0, 0, 0)
        };

        var inspectorLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4
        };
        inspectorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inspectorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        inspectorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        inspectorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        inspectorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        var lblReq = new Label { Text = "Son Gönderilen POST JSON Gövdesi (Bağlam Dizisi):", Font = UITheme.SubtitleFont, ForeColor = UITheme.TextSecondary, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
        _rtbLastRequestJson = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            Font = UITheme.MonoFont,
            BackColor = Color.FromArgb(15, 23, 42),
            ForeColor = Color.FromArgb(147, 197, 253),
            BorderStyle = BorderStyle.FixedSingle,
            Text = "// Henüz bir HTTP POST isteği gönderilmedi."
        };

        var lblRes = new Label { Text = "Son Alınan JSON Yanıtı:", Font = UITheme.SubtitleFont, ForeColor = UITheme.TextSecondary, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
        _rtbLastResponseJson = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            Font = UITheme.MonoFont,
            BackColor = Color.FromArgb(15, 23, 42),
            ForeColor = Color.FromArgb(134, 239, 172),
            BorderStyle = BorderStyle.FixedSingle,
            Text = "// Yanıt alındığında JSON çıktısı burada görüntülenecektir."
        };

        inspectorLayout.Controls.Add(lblReq, 0, 0);
        inspectorLayout.Controls.Add(_rtbLastRequestJson, 0, 1);
        inspectorLayout.Controls.Add(lblRes, 0, 2);
        inspectorLayout.Controls.Add(_rtbLastResponseJson, 0, 3);
        grpInspector.Controls.Add(inspectorLayout);

        layout.Controls.Add(grpConn, 0, 0);
        layout.Controls.Add(grpInspector, 1, 0);
        _tabSettings.Controls.Add(layout);
    }

    private void BuildAboutTab()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UITheme.PageBackground
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var grpStudent = new GroupBox
        {
            Text = "Öğrenci ve Ders Bilgileri",
            Font = UITheme.SectionFont,
            ForeColor = UITheme.TextPrimary,
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16),
            Margin = new Padding(0, 0, 8, 0)
        };

        var rtbStudent = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            ForeColor = UITheme.TextPrimary,
            Font = new Font("Segoe UI", 10f),
            Text =
                "Adı Soyadı        : Gürkan Özkan\n" +
                "Öğrenci Numarası  : 250542023\n" +
                "Bölüm             : Yazılım Mühendisliği\n" +
                "Üniversite        : Fırat Üniversitesi\n" +
                "Ders              : Nesne Tabanlı Programlama (YMH 219)\n" +
                "Ödev              : LLM ile Sohbet Botu (Chatbot with LLMs)\n" +
                "GitHub Deposu     : github.com/grknozkan/YMH219-Chatbot\n" +
                "Son Teslim Tarihi : 20.12.2026\n\n" +
                "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                "Desteklenen Sohbet Komutları:\n" +
                "  • /temizle (veya /clear) : Konuşma geçmişini temizler.\n" +
                "  • /bilgi   (veya /info)  : Aktif model ve bağlam özetini gösterir.\n" +
                "  • /yardim  (veya /help)  : Kullanım ipuçlarını listeler.\n\n" +
                "Kapsam ve Güvenlik:\n" +
                "  • Yerel Ollama (http://localhost:11434) ücretsiz ve\n" +
                "    API anahtarı gerektirmeden çalışır.\n" +
                "  • İsteğe bağlı Bulut API anahtarları kaynak koda gömülmez;\n" +
                "    .gitignore içindeki appsettings.local.json veya LLM_API_KEY\n" +
                "    ortam değişkeni ile yönetilir."
        };
        grpStudent.Controls.Add(rtbStudent);

        var grpArchitecture = new GroupBox
        {
            Text = "Nesne Tabanlı Mimari (OOP) ve Ders Kavramları",
            Font = UITheme.SectionFont,
            ForeColor = UITheme.TextPrimary,
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16),
            Margin = new Padding(8, 0, 0, 0)
        };

        var rtbArch = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            ForeColor = UITheme.TextPrimary,
            Font = new Font("Segoe UI", 9.6f),
            Text =
                "1. Kapsülleme ve Servis Katmanı (ChatServisi)\n" +
                "   • Tüm HTTP haberleşmesi, JSON serileştirme ve konuşma geçmişi\n" +
                "     IChatServisi arayüzünü uygulayan ChatServisi sınıfında kapsüllenir.\n" +
                "   • MainForm, ağ veya JSON ayrıntılarını bilmez; yalnızca servisi çağırır.\n\n" +
                "2. HttpClient POST ve System.Text.Json\n" +
                "   • Ollama (/api/chat) ve OpenAI-uyumlu (/v1/chat/completions) uç noktalarına\n" +
                "     asenkron HTTP POST isteği gönderilir.\n" +
                "   • İstek gövdeleri DTO kayıtları ile serileştirilir; yanıtlar JsonDocument ile\n" +
                "     güvenli biçimde çözümlenir.\n\n" +
                "3. Asenkron Programlama (async / await + CancellationToken)\n" +
                "   • Uzun süren LLM yanıtları sırasında Windows Forms arayüzü donmaz.\n" +
                "   • Kullanıcı isterse '⏹ İptal' butonuyla devam eden isteği iptal edebilir.\n\n" +
                "4. Konuşma Geçmişi (Bağlam Yönetimi)\n" +
                "   • List<ChatMessage> koleksiyonunda tüm kullanıcı ve asistan mesajları tutulur.\n" +
                "   • Her yeni istekte sistem talimatı + önceki mesajlar birlikte gönderilerek\n" +
                "     modelin konuşma bağlamını hatırlaması sağlanır.\n\n" +
                "5. Hata Yönetimi ve Dayanıklılık\n" +
                "   • LlmConnectionException, LlmConfigurationException, LlmServiceException\n" +
                "     sınıfları ile sunucuya erişilememesi, zaman aşımı veya geçersiz model\n" +
                "     durumlarında uygulama çökmeden açıklayıcı Türkçe geri bildirim verilir."
        };
        grpArchitecture.Controls.Add(rtbArch);

        layout.Controls.Add(grpStudent, 0, 0);
        layout.Controls.Add(grpArchitecture, 1, 0);
        _tabAbout.Controls.Add(layout);
    }
}
