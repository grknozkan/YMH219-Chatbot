using ChatbotApp.Exceptions;
using ChatbotApp.Models;
using ChatbotApp.Services;
using ChatbotApp.Services.Interfaces;
using ChatbotApp.UI;

namespace ChatbotApp.Forms;

public sealed partial class MainForm : Form
{
    private readonly IChatServisi _chatServisi;
    private readonly IChatHistoryStorageService _historyStorage;
    private readonly ISettingsStorageService _settingsStorage;

    private CancellationTokenSource? _activeRequestCts;
    private bool _isBusy;
    private bool _suppressUiEvents;

    public MainForm(
        IChatServisi chatServisi,
        IChatHistoryStorageService historyStorage,
        ISettingsStorageService settingsStorage)
    {
        _chatServisi = chatServisi;
        _historyStorage = historyStorage;
        _settingsStorage = settingsStorage;

        InitializeComponent();
        WireEvents();
        InitializeUiState();
    }

    private void WireEvents()
    {
        Shown += async (_, _) => await OnFormShownAsync();

        _cmbProvider.SelectedIndexChanged += (_, _) => OnProviderChanged();
        _cmbModel.TextChanged += (_, _) => SyncModelBadge();
        _cmbModel.SelectedIndexChanged += (_, _) => ApplyLiveProviderAndModel();
        _cmbModel.Leave += (_, _) => ApplyLiveProviderAndModel();

        _btnRefreshModels.Click += async (_, _) => await RefreshModelsAsync(showUserFeedback: true);
        _btnTestConnection.Click += async (_, _) => await TestConnectionAsync();

        _cmbRolePreset.SelectedIndexChanged += (_, _) => OnRolePresetSelected();
        _btnApplySystemPrompt.Click += (_, _) => ApplySystemPrompt(showBannerFeedback: true);

        _btnSaveJson.Click += async (_, _) => await SaveHistoryJsonAsync();
        _btnLoadJson.Click += async (_, _) => await LoadHistoryJsonAsync();
        _btnExportTxt.Click += async (_, _) => await ExportHistoryTextAsync();
        _btnClearChat.Click += (_, _) => ClearConversation(withConfirmation: true);

        _btnCloseError.Click += (_, _) => HideErrorBanner();

        _btnSend.Click += async (_, _) => await HandleSendInputAsync();
        _btnCancel.Click += (_, _) => CancelActiveRequest();
        _txtMessageInput.KeyDown += OnMessageInputKeyDown;

        _chkShowApiKey.CheckedChanged += (_, _) =>
        {
            _txtCloudApiKey.UseSystemPasswordChar = !_chkShowApiKey.Checked;
        };

        _btnSaveSettings.Click += (_, _) => SaveSettingsFromTab();
        _btnResetSettings.Click += (_, _) => ResetSettingsToDefaults();
        _btnSimulateError.Click += async (_, _) => await RunUnreachableServiceTestAsync();
    }

    private void InitializeUiState()
    {
        _suppressUiEvents = true;

        foreach (var preset in SystemRolePreset.Presets)
        {
            _cmbRolePreset.Items.Add(preset);
        }

        _cmbRolePreset.SelectedIndex = 0;

        LoadSettingsIntoControls(_chatServisi.Ayarlar);
        _suppressUiEvents = false;

        SetStatus(AppStatus.Ready, "Hazır — Yerel Ollama veya Bulut API ile sohbete başlayabilirsiniz.");
        UpdateContextCounters();
        AppendSystemNotice(
            "YMH 219 LLM Sohbet Botuna hoş geldiniz! " +
            "Mesaj yazarak sohbete başlayabilir, sol panelden model/sistem rolü seçebilir veya /yardim yazarak komutları görebilirsiniz.");
    }

    private void LoadSettingsIntoControls(ChatSettings settings)
    {
        _cmbProvider.SelectedIndex = settings.Provider == LlmProviderType.Ollama ? 0 : 1;

        if (!_cmbModel.Items.Contains(settings.ModelName) && !string.IsNullOrWhiteSpace(settings.ModelName))
        {
            _cmbModel.Items.Add(settings.ModelName);
        }

        _cmbModel.Text = settings.ModelName;
        _txtSystemPrompt.Text = settings.SystemPrompt;

        _txtOllamaUrl.Text = settings.OllamaBaseUrl;
        _txtCloudEndpoint.Text = settings.CloudApiEndpoint;
        _txtCloudApiKey.Text = settings.CloudApiKey;
        _numTemperature.Value = Math.Clamp((decimal)settings.Temperature, _numTemperature.Minimum, _numTemperature.Maximum);
        _numTimeoutSeconds.Value = Math.Clamp(settings.TimeoutSeconds, (int)_numTimeoutSeconds.Minimum, (int)_numTimeoutSeconds.Maximum);
        _numMaxContext.Value = Math.Clamp(settings.MaxContextMessages, (int)_numMaxContext.Minimum, (int)_numMaxContext.Maximum);

        SyncModelBadge();
    }

    private async Task OnFormShownAsync()
    {
        if (_chatServisi.Ayarlar.Provider == LlmProviderType.Ollama)
        {
            await RefreshModelsAsync(showUserFeedback: false);
        }
    }

    private void OnProviderChanged()
    {
        if (_suppressUiEvents)
        {
            return;
        }

        var settings = BuildSettingsFromControls();
        if (settings.Provider == LlmProviderType.OpenAiCompatible &&
            (string.IsNullOrWhiteSpace(settings.ModelName) || settings.ModelName.Contains(':')))
        {
            _cmbModel.Text = "gpt-4o-mini";
            settings.ModelName = "gpt-4o-mini";
        }
        else if (settings.Provider == LlmProviderType.Ollama &&
                 (string.IsNullOrWhiteSpace(settings.ModelName) || settings.ModelName.StartsWith("gpt-", StringComparison.OrdinalIgnoreCase)))
        {
            _cmbModel.Text = "qwen2.5:latest";
            settings.ModelName = "qwen2.5:latest";
        }

        _chatServisi.UpdateSettings(settings);
        SyncModelBadge();
        SetStatus(AppStatus.Ready, $"Sağlayıcı güncellendi: {(settings.Provider == LlmProviderType.Ollama ? "Ollama (Yerel)" : "OpenAI-Uyumlu Bulut API")}");
    }

    private void ApplyLiveProviderAndModel()
    {
        if (_suppressUiEvents)
        {
            return;
        }

        var settings = BuildSettingsFromControls();
        _chatServisi.UpdateSettings(settings);
        SyncModelBadge();
    }

    private void OnRolePresetSelected()
    {
        if (_suppressUiEvents || _cmbRolePreset.SelectedItem is not SystemRolePreset preset)
        {
            return;
        }

        if (!string.IsNullOrEmpty(preset.Prompt))
        {
            _txtSystemPrompt.Text = preset.Prompt;
        }
        else
        {
            _txtSystemPrompt.Focus();
        }
    }

    private void ApplySystemPrompt(bool showBannerFeedback)
    {
        string prompt = _txtSystemPrompt.Text.Trim();
        _chatServisi.SetSystemPrompt(prompt);

        if (showBannerFeedback)
        {
            string preview = string.IsNullOrWhiteSpace(prompt)
                ? "Sistem talimatı temizlendi (serbest mod)."
                : $"Sistem talimatı güncellendi: \"{(prompt.Length > 90 ? prompt[..90] + "..." : prompt)}\"";
            AppendSystemNotice(preview);
            SetStatus(AppStatus.Ready, "Sistem talimatı (bot rolü) güncellendi.");
        }
    }

    private async void OnMessageInputKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            e.Handled = true;
            await HandleSendInputAsync();
        }
    }

    public async Task HandleSendInputAsync()
    {
        if (_isBusy)
        {
            return;
        }

        string rawInput = _txtMessageInput.Text.Trim();
        if (string.IsNullOrEmpty(rawInput))
        {
            return;
        }

        HideErrorBanner();

        // Eğik çizgi (/) komut kontrolü
        var slashResult = SlashCommandProcessor.Parse(rawInput);
        if (slashResult.Action != SlashCommandAction.None)
        {
            _txtMessageInput.Clear();
            HandleSlashCommand(slashResult);
            return;
        }

        ApplyLiveProviderAndModel();
        _chatServisi.SetSystemPrompt(_txtSystemPrompt.Text.Trim());

        _txtMessageInput.Clear();
        AppendChatMessage(new ChatMessage(ChatRole.User, rawInput));

        SetBusyState(true);
        SetStatus(AppStatus.WaitingResponse, $"{_chatServisi.Ayarlar.ModelName} yanıt üretiyor...");

        _activeRequestCts?.Dispose();
        _activeRequestCts = new CancellationTokenSource();

        try
        {
            var result = await _chatServisi.SendMessageAsync(rawInput, _activeRequestCts.Token);

            AppendChatMessage(result.AssistantMessage);
            UpdateJsonInspector(result.RequestJsonPreview, result.ResponseJsonPreview);
            UpdateContextCounters();

            _statusDurationLabel.Text = $"Son yanıt: {result.Duration.TotalSeconds:0.00} sn";
            SetStatus(AppStatus.Connected, $"Yanıt alındı ({result.ModelUsed} · {result.Duration.TotalSeconds:0.00} sn)");
        }
        catch (OperationCanceledException)
        {
            AppendSystemNotice("İstek kullanıcı tarafından iptal edildi.");
            SetStatus(AppStatus.Cancelled, "İstek iptal edildi.");
        }
        catch (LlmServiceException ex)
        {
            ShowErrorBanner(ex.UserFriendlyMessage);
            AppendErrorNotice(ex.UserFriendlyMessage);
            UpdateJsonInspector(_chatServisi.LastRequestJsonPreview, _chatServisi.LastResponseJsonPreview);
            SetStatus(AppStatus.Error, "LLM servisi hatası — ayrıntı için kırmızı uyarı bandına bakın.");
        }
        catch (Exception ex)
        {
            string fallback = $"Beklenmeyen bir hata oluştu: {ex.Message}";
            ShowErrorBanner(fallback);
            AppendErrorNotice(fallback);
            SetStatus(AppStatus.Error, "Beklenmeyen hata.");
        }
        finally
        {
            SetBusyState(false);
            _txtMessageInput.Focus();
        }
    }

    private void HandleSlashCommand(SlashCommandResult result)
    {
        switch (result.Action)
        {
            case SlashCommandAction.ClearHistory:
                ClearConversation(withConfirmation: false);
                AppendSystemNotice(result.FeedbackMessage ?? "Konuşma geçmişi temizlendi.");
                break;

            case SlashCommandAction.ShowHelp:
                AppendSystemNotice(result.FeedbackMessage ?? string.Empty);
                break;

            case SlashCommandAction.ShowContextInfo:
                var s = _chatServisi.Ayarlar;
                string info =
                    $"Aktif Sağlayıcı: {(s.Provider == LlmProviderType.Ollama ? "Ollama (Yerel)" : "OpenAI-Uyumlu Bulut API")}\n" +
                    $"Aktif Model    : {s.ModelName}\n" +
                    $"Bağlam Geçmişi : {_chatServisi.KonusmaGecmisi.Count} mesaj ({_chatServisi.KonusmaGecmisi.Count / 2} tur)\n" +
                    $"Sıcaklık       : {s.Temperature:0.00} | Maks. Bağlam: {s.MaxContextMessages} mesaj";
                AppendSystemNotice(info);
                break;

            case SlashCommandAction.UnknownCommand:
                AppendErrorNotice(result.FeedbackMessage ?? "Bilinmeyen komut.");
                break;
        }
    }

    private void CancelActiveRequest()
    {
        if (_activeRequestCts is not null && !_activeRequestCts.IsCancellationRequested)
        {
            _activeRequestCts.Cancel();
        }
    }

    public async Task RefreshModelsAsync(bool showUserFeedback)
    {
        if (_isBusy)
        {
            return;
        }

        ApplyLiveProviderAndModel();
        SetStatus(AppStatus.Connecting, "Yüklü modeller sorgulanıyor...");

        try
        {
            var models = await _chatServisi.GetAvailableModelsAsync();
            string previousModel = _cmbModel.Text.Trim();

            _suppressUiEvents = true;
            _cmbModel.Items.Clear();
            foreach (string model in models)
            {
                _cmbModel.Items.Add(model);
            }

            if (models.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(previousModel) && models.Contains(previousModel))
                {
                    _cmbModel.SelectedItem = previousModel;
                }
                else
                {
                    // Türkçe desteği güçlü qwen2.5 varsa öncelik ver
                    string preferred = models.FirstOrDefault(m => m.StartsWith("qwen2.5", StringComparison.OrdinalIgnoreCase))
                        ?? models[0];
                    _cmbModel.SelectedItem = preferred;
                }
            }
            else if (!string.IsNullOrWhiteSpace(previousModel))
            {
                _cmbModel.Text = previousModel;
            }

            _suppressUiEvents = false;
            ApplyLiveProviderAndModel();
            HideErrorBanner();

            string statusMsg = models.Count > 0
                ? $"Bağlandı — {models.Count} model bulundu ({string.Join(", ", models.Take(3))})"
                : "Ollama bağlı ancak yüklü model bulunamadı.";
            SetStatus(AppStatus.Connected, statusMsg);

            if (showUserFeedback)
            {
                AppendSystemNotice(statusMsg);
            }
        }
        catch (LlmServiceException ex)
        {
            SetStatus(AppStatus.Error, "Model listesi alınamadı (servis erişilemiyor).");
            if (showUserFeedback)
            {
                ShowErrorBanner(ex.UserFriendlyMessage);
                AppendErrorNotice(ex.UserFriendlyMessage);
            }
        }
    }

    private async Task TestConnectionAsync()
    {
        if (_isBusy)
        {
            return;
        }

        ApplyLiveProviderAndModel();
        SetBusyState(true);
        HideErrorBanner();
        SetStatus(AppStatus.Connecting, "LLM servisi bağlantısı test ediliyor...");

        try
        {
            string message = await _chatServisi.TestConnectionAsync();
            SetStatus(AppStatus.Connected, message);
            AppendSystemNotice($"✓ {message}");
        }
        catch (LlmServiceException ex)
        {
            ShowErrorBanner(ex.UserFriendlyMessage);
            AppendErrorNotice(ex.UserFriendlyMessage);
            SetStatus(AppStatus.Error, "Bağlantı testi başarısız.");
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private async Task SaveHistoryJsonAsync()
    {
        if (_chatServisi.KonusmaGecmisi.Count == 0)
        {
            MessageBox.Show(this, "Kaydedilecek sohbet geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Sohbet Geçmişini JSON Olarak Kaydet",
            Filter = "JSON Sohbet Dosyası (*.json)|*.json",
            FileName = $"sohbet_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.json"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var document = BuildSessionDocument();
            await _historyStorage.SaveAsJsonAsync(dialog.FileName, document);
            SetStatus(AppStatus.Connected, $"Sohbet geçmişi kaydedildi: {Path.GetFileName(dialog.FileName)}");
            AppendSystemNotice($"Sohbet geçmişi JSON dosyasına kaydedildi: {dialog.FileName}");
        }
        catch (ChatHistoryStorageException ex)
        {
            ShowErrorBanner(ex.Message);
            MessageBox.Show(this, ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task LoadHistoryJsonAsync()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Sohbet Geçmişi Yükle (JSON)",
            Filter = "JSON Sohbet Dosyası (*.json)|*.json"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var doc = await _historyStorage.LoadFromJsonAsync(dialog.FileName);
            _chatServisi.LoadHistory(doc.Messages);

            if (!string.IsNullOrWhiteSpace(doc.SystemPrompt))
            {
                _txtSystemPrompt.Text = doc.SystemPrompt;
                _chatServisi.SetSystemPrompt(doc.SystemPrompt);
            }

            if (!string.IsNullOrWhiteSpace(doc.ModelName))
            {
                _cmbModel.Text = doc.ModelName;
                ApplyLiveProviderAndModel();
            }

            _rtbChat.Clear();
            AppendSystemNotice($"Sohbet geçmişi yüklendi ({doc.Messages.Count} mesaj · Kayıt: {doc.SavedAt:dd.MM.yyyy HH:mm}). Bağlam korundu.");
            foreach (var msg in _chatServisi.KonusmaGecmisi)
            {
                AppendChatMessage(msg);
            }

            UpdateContextCounters();
            SetStatus(AppStatus.Connected, $"Geçmiş yüklendi ({doc.Messages.Count} mesaj).");
        }
        catch (ChatHistoryStorageException ex)
        {
            ShowErrorBanner(ex.Message);
            MessageBox.Show(this, ex.Message, "Okuma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task ExportHistoryTextAsync()
    {
        if (_chatServisi.KonusmaGecmisi.Count == 0)
        {
            MessageBox.Show(this, "Dışa aktarılacak sohbet mesajı bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Sohbet Dökümünü TXT Olarak Dışa Aktar",
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"sohbet_dokumu_{DateTime.Now:yyyyMMdd_HHmm}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var document = BuildSessionDocument();
            await _historyStorage.ExportAsTextAsync(dialog.FileName, document);
            SetStatus(AppStatus.Connected, $"TXT dökümü dışa aktarıldı: {Path.GetFileName(dialog.FileName)}");
            AppendSystemNotice($"Sohbet dökümü dışa aktarıldı: {dialog.FileName}");
        }
        catch (ChatHistoryStorageException ex)
        {
            ShowErrorBanner(ex.Message);
            MessageBox.Show(this, ex.Message, "Dışa Aktarma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearConversation(bool withConfirmation)
    {
        if (withConfirmation && _chatServisi.KonusmaGecmisi.Count > 0)
        {
            var answer = MessageBox.Show(
                this,
                "Tüm konuşma geçmişi ve bağlam belleği temizlensin mi?",
                "Geçmişi Temizle",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }
        }

        _chatServisi.ClearHistory();
        _rtbChat.Clear();
        HideErrorBanner();
        UpdateContextCounters();
        _statusDurationLabel.Text = "Son yanıt: —";
        SetStatus(AppStatus.Ready, "Konuşma geçmişi temizlendi.");
    }

    private void SaveSettingsFromTab()
    {
        try
        {
            var settings = BuildSettingsFromControls();
            _chatServisi.UpdateSettings(settings);
            _settingsStorage.SaveSettings(settings);
            SyncModelBadge();
            HideErrorBanner();
            SetStatus(AppStatus.Connected, "Ayarlar yerel dosyaya (appsettings.local.json) kaydedildi.");
            MessageBox.Show(
                this,
                $"Ayarlar uygulandı ve güvenli yerel dosyaya kaydedildi:\n{_settingsStorage.LocalSettingsPath}\n\nNot: Bu dosya .gitignore içinde hariç tutulmuştur.",
                "Ayarlar Kaydedildi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowErrorBanner($"Ayarlar kaydedilemedi: {ex.Message}");
        }
    }

    private void ResetSettingsToDefaults()
    {
        var defaults = new ChatSettings();
        _suppressUiEvents = true;
        LoadSettingsIntoControls(defaults);
        _cmbRolePreset.SelectedIndex = 0;
        _suppressUiEvents = false;
        _chatServisi.UpdateSettings(defaults);
        SetStatus(AppStatus.Ready, "Varsayılan Ollama ayarlarına dönüldü.");
    }

    public async Task RunUnreachableServiceTestAsync(HttpMessageHandler? overrideHandler = null)
    {
        if (_isBusy)
        {
            return;
        }

        SetBusyState(true);
        SetStatus(AppStatus.Connecting, "Erişilemeyen sunucu hata senaryosu test ediliyor...");

        var brokenSettings = _chatServisi.Ayarlar;
        brokenSettings.Provider = LlmProviderType.Ollama;
        brokenSettings.OllamaBaseUrl = "http://localhost:19999";
        brokenSettings.TimeoutSeconds = 5;

        HttpClient? customClient = overrideHandler is not null ? new HttpClient(overrideHandler, disposeHandler: true) : null;
        using var testService = new ChatServisi(brokenSettings, customClient);
        try
        {
            await testService.SendMessageAsync("Bağlantı testi");
        }
        catch (LlmServiceException ex)
        {
            _mainTabs.SelectedTab = _tabChat;
            ShowErrorBanner(ex.UserFriendlyMessage);
            AppendErrorNotice($"[Hata Yönetimi Testi] {ex.UserFriendlyMessage}");
            SetStatus(AppStatus.Error, "Hata güvenli şekilde yakalandı — uygulama çökmeden çalışmaya devam ediyor.");
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private ChatSettings BuildSettingsFromControls()
    {
        return new ChatSettings
        {
            Provider = _cmbProvider.SelectedIndex == 1 ? LlmProviderType.OpenAiCompatible : LlmProviderType.Ollama,
            OllamaBaseUrl = _txtOllamaUrl.Text.Trim(),
            CloudApiEndpoint = _txtCloudEndpoint.Text.Trim(),
            CloudApiKey = _txtCloudApiKey.Text.Trim(),
            ModelName = _cmbModel.Text.Trim(),
            SystemPrompt = _txtSystemPrompt.Text.Trim(),
            Temperature = (double)_numTemperature.Value,
            TimeoutSeconds = (int)_numTimeoutSeconds.Value,
            MaxContextMessages = (int)_numMaxContext.Value
        };
    }

    private ChatSessionDocument BuildSessionDocument()
    {
        var s = _chatServisi.Ayarlar;
        return new ChatSessionDocument
        {
            SavedAt = DateTime.Now,
            Provider = s.Provider,
            ModelName = s.ModelName,
            SystemPrompt = s.SystemPrompt,
            Messages = _chatServisi.KonusmaGecmisi.ToList()
        };
    }

    private void SetBusyState(bool busy)
    {
        _isBusy = busy;
        _btnSend.Enabled = !busy;
        _btnCancel.Enabled = busy;
        _btnTestConnection.Enabled = !busy;
        _btnRefreshModels.Enabled = !busy;
        _btnLoadJson.Enabled = !busy;
        _btnSimulateError.Enabled = !busy;
        _txtMessageInput.ReadOnly = busy;
    }

    private void SetStatus(AppStatus status, string statusMessage)
    {
        var (text, backColor, foreColor) = UITheme.GetStatusBadgeStyle(status);
        _lblStatusBadge.Text = text;
        _lblStatusBadge.BackColor = backColor;
        _lblStatusBadge.ForeColor = foreColor;
        _statusLabel.Text = statusMessage;
    }

    private void SyncModelBadge()
    {
        string model = string.IsNullOrWhiteSpace(_cmbModel.Text) ? "Seçilmedi" : _cmbModel.Text.Trim();
        string providerTag = _cmbProvider.SelectedIndex == 1 ? "API" : "Ollama";
        _lblModelBadge.Text = $"{providerTag}: {model}";
    }

    private void UpdateContextCounters()
    {
        int count = _chatServisi.KonusmaGecmisi.Count;
        int turns = count / 2;
        _lblContextSummary.Text = $"Bağlam: {count} mesaj ({turns} soru-cevap turu)";
        _statusContextLabel.Text = $"Bağlam: {count} mesaj";
    }

    private void UpdateJsonInspector(string requestJson, string responseJson)
    {
        if (!string.IsNullOrWhiteSpace(requestJson))
        {
            _rtbLastRequestJson.Text = requestJson;
        }

        if (!string.IsNullOrWhiteSpace(responseJson))
        {
            _rtbLastResponseJson.Text = responseJson;
        }
    }

    private void ShowErrorBanner(string message)
    {
        _lblErrorBanner.Text = $"⚠ {message}";
        _errorBannerPanel.Visible = true;
    }

    private void HideErrorBanner()
    {
        _errorBannerPanel.Visible = false;
        _lblErrorBanner.Text = string.Empty;
    }

    private void AppendChatMessage(ChatMessage message)
    {
        bool isUser = message.Role == ChatRole.User;
        string icon = isUser ? "👤 Sen" : $"🤖 Asistan ({message.ModelName ?? _chatServisi.Ayarlar.ModelName})";
        string durationSuffix = !isUser && message.ResponseDurationMs.HasValue
            ? $" · {message.ResponseDurationMs.Value / 1000.0:0.00} sn"
            : string.Empty;

        Color accent = isUser ? UITheme.UserBubbleAccent : UITheme.AssistantBubbleAccent;

        AppendFormattedBlock(
            header: $"[{message.Timestamp:HH:mm:ss}] {icon}{durationSuffix}",
            body: message.Content,
            headerColor: accent,
            bodyColor: UITheme.TextPrimary,
            italicBody: false);
    }

    private void AppendSystemNotice(string text)
    {
        AppendFormattedBlock(
            header: $"[{DateTime.Now:HH:mm:ss}] ⚙ Sistem",
            body: text,
            headerColor: UITheme.SystemBubbleAccent,
            bodyColor: UITheme.TextSecondary,
            italicBody: true);
    }

    private void AppendErrorNotice(string text)
    {
        AppendFormattedBlock(
            header: $"[{DateTime.Now:HH:mm:ss}] ⚠ Servis Hatası",
            body: text,
            headerColor: UITheme.DangerColor,
            bodyColor: UITheme.DangerColor,
            italicBody: false);
    }

    private void AppendFormattedBlock(string header, string body, Color headerColor, Color bodyColor, bool italicBody)
    {
        _rtbChat.SelectionStart = _rtbChat.TextLength;
        _rtbChat.SelectionLength = 0;

        if (_rtbChat.TextLength > 0)
        {
            _rtbChat.AppendText(Environment.NewLine);
        }

        _rtbChat.SelectionFont = UITheme.ChatHeaderFont;
        _rtbChat.SelectionColor = headerColor;
        _rtbChat.AppendText(header + Environment.NewLine);

        _rtbChat.SelectionFont = italicBody
            ? new Font(UITheme.ChatBodyFont, FontStyle.Italic)
            : UITheme.ChatBodyFont;
        _rtbChat.SelectionColor = bodyColor;
        _rtbChat.AppendText(body + Environment.NewLine);

        _rtbChat.SelectionStart = _rtbChat.TextLength;
        _rtbChat.ScrollToCaret();
    }

    // Ekran görüntüsü alma yardımcıları (doğrulama ve dokümantasyon için)
    internal void SelectTabForCapture(int tabIndex)
    {
        if (tabIndex >= 0 && tabIndex < _mainTabs.TabPages.Count)
        {
            _mainTabs.SelectedIndex = tabIndex;
            PerformLayout();
            Refresh();
        }
    }

    internal async Task SendProgrammaticMessageAsync(string message)
    {
        _txtMessageInput.Text = message;
        await HandleSendInputAsync();
    }
}
