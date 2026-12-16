# YMH219 — LLM Sohbet Botu (Chatbot Studio)

> **Nesne Tabanlı Programlama (YMH 219) · Laboratuvar / Ek Uygulama Ödevi**  
> Yerel **Ollama** ve İsteğe Bağlı **OpenAI-Uyumlu Bulut API** Desteğiyle Bağlam Koruyabilen Windows Forms Sohbet Botu Uygulaması

---

## 👨‍🎓 Öğrenci Bilgileri

| Alan | Bilgi |
|---|---|
| **Adı Soyadı** | Gürkan Özkan |
| **Öğrenci Numarası** | 250542023 |
| **Bölüm** | Yazılım Mühendisliği |
| **Üniversite** | Fırat Üniversitesi |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
| **GitHub Kullanıcı Adı** | [@grknozkan](https://github.com/grknozkan) |
| **Repository Adı** | [YMH219-Chatbot](https://github.com/grknozkan/YMH219-Chatbot) |
| **Son Teslim Tarihi** | 20.12.2026 |

---

## 📌 Proje Amacı ve Kısa Açıklama

Bu proje, **C# / .NET 10** ve **Windows Forms** ortamında bir Büyük Dil Modeline (LLM) bağlanarak kullanıcıyla çok turlu (bağlamlı) sohbet edebilen nesne yönelimli bir masaüstü sohbet botu uygulamasıdır.

Projenin temel odağı; tüm HTTP haberleşmesini (`HttpClient` POST), JSON serileştirme/çözümleme işlemlerini (`System.Text.Json`), asenkron akışı (`async`/`await` + `CancellationToken`), konuşma geçmişi koleksiyonunu (`List<ChatMessage>`) ve kapsamlı hata yönetimini **`ChatServisi`** adlı ayrı bir servis sınıfında kapsülleyerek temiz bir katmanlı mimari kurmaktır.

### Tercih Edilen LLM Altyapısı
- **Varsayılan (Önerilen) Sağlayıcı:** **Ollama (Yerel, Ücretsiz, API Anahtarı Gerektirmez)** — `http://localhost:11434/api/chat` uç noktası üzerinden bilgisayarda yüklü yerel modellerle (`qwen2.5:latest`, `llama3:latest`, `phi3:latest` vb.) tamamen çevrimdışı ve ücretsiz çalışır.
- **İsteğe Bağlı Sağlayıcı:** **OpenAI-Uyumlu Bulut API** — Ayarlar sekmesinden OpenAI veya OpenAI-uyumlu bulut uç noktaları seçilebilir. API anahtarları kaynak koda asla gömülmez; yalnızca `.gitignore` ile dışarıda tutulan `appsettings.local.json` dosyasından veya `LLM_API_KEY` ortam değişkeninden okunur.

---

## 📸 Ekran Görüntüleri

### 1. Çok Turlu Bağlamlı Sohbet, Model Seçimi ve Sistem Talimatı (Rol)
Kullanıcının mesaj göndermesi, önceki konuşmayı hatırlayan bağlamlı asistan yanıtı, sol panelde sağlayıcı/model seçimi, sistem rolü şablonları ve sohbet geçmişi kontrolleri:
![Çok Turlu Bağlamlı Sohbet](screenshots/01_chat_context_conversation.png)

### 2. Servis Ayarları, Güvenlik Politikası ve Canlı `System.Text.Json` POST İnceleyici
Ollama/Bulut API bağlantı ayarları, gizli API anahtarı güvenlik uyarısı ve `ChatServisi` tarafından gönderilen gerçek HTTP POST JSON gövdesi (konuşma geçmişi dizisi) ile alınan JSON yanıtı:
![Servis Ayarları ve JSON İnceleyici](screenshots/02_settings_json_inspector.png)

### 3. Erişilemeyen Servis ve Hata Yönetimi (Çökmeden Kurtarma)
LLM sunucusuna erişilemediğinde `LlmConnectionException` yakalanarak üstteki kırmızı uyarı bandı ve sohbet alanında anlaşılır Türkçe hata mesajı gösterilir; uygulama çökmeden çalışmaya devam eder:
![Hata Yönetimi Gösterimi](screenshots/04_error_handling_demo.png)

### 4. Nesne Tabanlı Mimari Özeti ve Öğrenci Bilgisi
Uygulamanın OOP katmanları, desteklenen sohbet komutları (`/temizle`, `/bilgi`, `/yardim`) ve öğrenci bilgileri:
![Mimari ve Öğrenci Bilgisi](screenshots/03_about_architecture.png)

---

## 🛠️ Kullanılan Teknolojiler ve Kütüphaneler

Uygulama, harici üçüncü parti bağımlılığa ihtiyaç duymadan modern .NET yerleşik kütüphaneleriyle geliştirilmiştir:

| Teknoloji / Kütüphane | Sürüm / Kapsam | Kullanım Amacı |
|---|---|---|
| **C# / .NET** | `.NET 10.0-windows` | Modern nesne yönelimli masaüstü uygulama geliştirme çatısı |
| **Windows Forms (WinForms)** | .NET Desktop SDK | 3 sekmeli grafiksel kullanıcı arayüzü (`TableLayoutPanel`, `RichTextBox`, `StatusStrip`) |
| **`System.Net.Http` (`HttpClient`)** | Yerleşik .NET | Asenkron HTTP `POST` (`/api/chat`, `/v1/chat/completions`) ve `GET` (`/api/tags`) istekleri |
| **`System.Text.Json`** | Yerleşik .NET | DTO kayıtları ile JSON istek gövdesi serileştirme, `JsonDocument` ile yanıt çözümleme ve geçmiş kaydetme/yükleme |
| **`System.Threading` (`CancellationToken`)** | Yerleşik .NET | Arayüzü dondurmadan asenkron bekleme, zaman aşımı ve kullanıcı kaynaklı istek iptali |
| **Ollama REST API** | Yerel (`localhost:11434`) | Ücretsiz ve yerel büyük dil modeli (LLM) çalıştırma altyapısı |

> **NuGet Notu:** `HttpClient` ve `System.Text.Json` .NET SDK ile yerleşik geldiği için ek bir harici NuGet paketi gerekmez; proje her bilgisayarda saniyeler içinde derlenir.

---

## 🏗️ Proje Klasör Yapısı ve Nesne Tabanlı Tasarım (OOP)

```text
YMH219-Chatbot/
├── .gitignore                                    # bin/, obj/, .vs/, .env ve appsettings.local.json filtreleri
├── YMH219-Chatbot.sln                            # Visual Studio Çözüm Dosyası
├── appsettings.example.json                      # API anahtarsız örnek yapılandırma şablonu
├── README.md                                     # Proje dokümantasyonu
├── screenshots/                                  # Uygulama ekran görüntüleri
│   ├── 01_chat_context_conversation.png
│   ├── 02_settings_json_inspector.png
│   ├── 03_about_architecture.png
│   └── 04_error_handling_demo.png
├── scripts/                                      # Hızlı derleme ve çalıştırma betikleri
│   ├── build.bat
│   └── run.bat
└── src/
    └── ChatbotApp/
        ├── Exceptions/                           # Özel hata hiyerarşisi
        │   ├── ChatHistoryStorageException.cs
        │   ├── LlmConfigurationException.cs
        │   ├── LlmConnectionException.cs
        │   └── LlmServiceException.cs
        ├── Models/                               # Alan modelleri ve enum türleri
        │   ├── AppStatus.cs
        │   ├── ChatMessage.cs
        │   ├── ChatResponseResult.cs
        │   ├── ChatRole.cs
        │   ├── ChatSessionDocument.cs
        │   ├── ChatSettings.cs
        │   ├── LlmProviderType.cs
        │   └── SystemRolePreset.cs
        ├── Services/
        │   ├── Interfaces/                       # Soyutlama (Abstraction) sözleşmeleri
        │   │   ├── IChatHistoryStorageService.cs
        │   │   ├── IChatServisi.cs
        │   │   └── ISettingsStorageService.cs
        │   ├── ChatHistoryStorageService.cs      # JSON kaydetme/yükleme ve TXT dışa aktarma
        │   ├── ChatServisi.cs                    # HttpClient, JSON ve bağlamı kapsülleyen ana servis
        │   ├── SettingsStorageService.cs         # Yerel ayar ve LLM_API_KEY güvenli yükleyicisi
        │   └── SlashCommandProcessor.cs          # /temizle, /bilgi, /yardim komut ayrıştırıcısı
        ├── UI/
        │   └── UITheme.cs                        # Renk paleti, tipografi ve durum rozeti yardımcıları
        ├── Forms/
        │   ├── MainForm.cs                       # Olay yönetimi ve servis orkestrasyonu
        │   └── MainForm.Designer.cs              # 3 sekmeli Windows Forms arayüz tasarımı
        ├── ScreenshotGenerator.cs                # Ekran görüntüsü alma yardımcısı
        └── Program.cs                            # Uygulama başlangıç noktası (STAThread)
```

### Uygulanan OOP ve Ders Kavramları
- **Kapsülleme (`ChatServisi`):** `HttpClient` örneği, `_konusmaGecmisi` listesi ve aktif `_ayarlar` nesnesi `private` alanlar olarak korunur; dış dünya yalnızca `IChatServisi` üzerinden kontrollü etkileşim kurar.
- **Soyutlama (Interfaces):** `MainForm`, doğrudan somut sınıflar yerine `IChatServisi`, `IChatHistoryStorageService` ve `ISettingsStorageService` arayüzlerine bağımlıdır.
- **Bağlam Yönetimi:** Her yeni mesajda aktif sistem talimatı (`role: "system"`) + önceki `user`/`assistant` mesaj koleksiyonu JSON dizisi halinde modele gönderilir. Hata oluşan istekler geçmişe eklenmez; böylece bağlam tutarlılığı bozulmaz.
- **Özel İstisna Hiyerarşisi:** `LlmServiceException` taban sınıfından türeyen `LlmConnectionException` ve `LlmConfigurationException` ile kullanıcıya teknik yığın izi yerine anlaşılır Türkçe rehberlik sunulur.

---

## ✨ Uygulamanın Temel Özellikleri

### 1. Asgari Uygulama Gereksinimleri
- [x] **Mesaj Gönderme ve Yanıt Görüntüleme:** Kullanıcı mesaj yazıp `Enter` tuşuyla veya **"➤ Gönder"** butonuyla gönderebilir; asistan yanıtı zaman damgası, model adı ve yanıt süresiyle birlikte renkli sohbet alanında görünür.
- [x] **Konuşma Geçmişi (Bağlam Yönetimi):** Önceki mesajlar `List<ChatMessage>` koleksiyonunda saklanır ve her istekte modele gönderilerek çok turlu bağlam korunur.
- [x] **Yerel (Ollama) ve Bulut API Desteği:** Varsayılan olarak ücretsiz yerel Ollama kullanılır; istenirse OpenAI-uyumlu bulut API'ye geçiş yapılabilir.
- [x] **Dayanıklı Hata Yönetimi:** Sunucu kapalı olduğunda, model bulunamadığında, zaman aşımı oluştuğunda veya API anahtarı hatalı olduğunda uygulama çökmeden kırmızı uyarı bandı ve açıklayıcı Türkçe mesaj gösterir.
- [x] **Ayrı Servis Sınıfında Kapsülleme:** Tüm LLM mantığı `ChatServisi` sınıfında soyutlanmıştır.
- [x] **API Anahtarı Güvenliği:** Kaynak kodda gömülü anahtar bulunmaz; `.env`, `appsettings.local.json`, `secrets.json` gibi dosyalar `.gitignore` ile hariç tutulmuştur.

### 2. İsteğe Bağlı Geliştirmeler (Tamamı Uygulandı)
- [x] **Sistem Talimatı / Bot Rolü:** Hazır şablonlar (*YMH 219 OOP Ders Asistanı*, *Genel Yardımcı*, *C# Kod İnceleyici*, *İngilizce-Türkçe Teknik Çevirmen*) veya özel sistem talimatı tanımlanabilir.
- [x] **Sohbet Geçmişini Dosyaya Kaydetme / Okuma:** Konuşmalar tüm bağlamı ve sistem talimatıyla birlikte **`.json`** olarak kaydedilip sonradan geri yüklenebilir; ayrıca okunabilir **`.txt`** dökümü olarak dışa aktarılabilir.
- [x] **Model Seçimi ve Otomatik Keşif:** Ollama'da kurulu tüm modeller (`/api/tags`) otomatik listelenir; kullanıcı tek tıkla model değiştirebilir veya özel model adı yazabilir.
- [x] **Geçmişi Temizleme Komutu:** Hem **"🧹 Temizle"** butonuyla hem de mesaj alanına **`/temizle`** (veya `/clear`) yazarak konuşma geçmişi sıfırlanabilir. Ayrıca `/bilgi` ve `/yardim` komutları desteklenir.
- [x] **İstek İptali ve Canlı JSON İnceleyici:** Uzun yanıtlar **"⏹ İptal"** ile kesilebilir; 2. sekmede gönderilen gerçek HTTP POST JSON gövdesi ve yanıtı canlı incelenebilir.

---

## 🚀 Kurulum ve Çalıştırma Adımları

### Ön Gereksinimler
- **İşletim Sistemi:** Windows 10 veya Windows 11 (64-bit)
- **.NET SDK:** .NET 10.0 SDK (Visual Studio 2022/2026 veya `dotnet` CLI)
- **Yerel LLM (Önerilen):** [Ollama](https://ollama.com/) kurulu ve en az bir model indirilmiş olmalıdır.

### Adım 1: Ollama Kurulumu ve Model İndirme (Yerel Kullanım)
```bash
# Ollama kurulduktan sonra Türkçe başarımı yüksek bir model indirin:
ollama pull qwen2.5:latest

# Alternatif modeller:
# ollama pull llama3:latest
# ollama pull phi3:latest
```
*(Ollama arka planda otomatik çalışır; çalışmıyorsa `ollama serve` komutu ile başlatabilirsiniz.)*

### Adım 2: Depoyu Klonlayın
```bash
git clone https://github.com/grknozkan/YMH219-Chatbot.git
cd YMH219-Chatbot
```

### Adım 3: Projeyi Derleyin
```bash
dotnet build YMH219-Chatbot.sln
```
*(Alternatif olarak `scripts\build.bat` dosyasına çift tıklayabilirsiniz.)*

### Adım 4: Uygulamayı Başlatın
```bash
dotnet run --project src/ChatbotApp/ChatbotApp.csproj
```
*(Alternatif olarak `scripts\run.bat` dosyasını çalıştırabilir veya `YMH219-Chatbot.sln` dosyasını Visual Studio'da açıp **F5** tuşuna basabilirsiniz.)*

### (İsteğe Bağlı) Bulut API ile Çalıştırma
1. Uygulamada **"⚙ Servis & Bağlantı Ayarları"** sekmesini açın.
2. Sağlayıcıyı **"OpenAI-Uyumlu Bulut API"** olarak seçin.
3. Uç nokta URL'sini ve API anahtarınızı girin (veya ortam değişkeni olarak `LLM_API_KEY` tanımlayın).
4. **"💾 Ayarları Uygula ve Kaydet"** dediğinizde bilgiler yalnızca `.gitignore` ile korunan `appsettings.local.json` dosyasına yazılır.

---

## ⚠️ Bilinen Sınırlamalar ve Geliştirme Notları

- **Yerel Donanım Performansı:** Yerel Ollama modellerinin yanıt süresi bilgisayarın RAM/VRAM ve CPU/GPU kapasitesine göre değişebilir. Varsayılan zaman aşımı `120 saniye` olarak ayarlanmıştır ve Ayarlar sekmesinden `300 saniye`'ye kadar artırılabilir.
- **Bağlam Penceresi Limiti:** Çok uzun sohbetlerde token sınırının aşılmasını önlemek için `ChatServisi` son `MaxContextMessages` (varsayılan `40`) mesajı sistem talimatıyla birlikte gönderir; bu limit Ayarlar sekmesinden değiştirilebilir.
- **Akış (Streaming) Yerine Tam Yanıt:** JSON çözümleme ve hata yönetimini ders kapsamında açık ve izlenebilir tutmak amacıyla istekler `stream: false` modunda gönderilmektedir. İleride `HttpCompletionOption.ResponseHeadersRead` ile kelime kelime akışlı (streaming) yanıt desteği eklenebilir.
- **Kullanım İlkeleri:** Uygulama tamamen eğitsel ve yasal amaçlı geliştirilmiştir.

---

## ✅ Teslim Kontrol Listesi

- [x] Depo adı föyde belirtilen `YMH219-Chatbot` kuralına uygun oluşturuldu.
- [x] `bin/`, `obj/`, `.vs/` derleme klasörleri ve gizli anahtar dosyaları (`.env`, `appsettings.local.json`) `.gitignore` ile hariç tutuldu.
- [x] `README.md` dosyasında proje amacı, seçilen LLM altyapısı, kullanılan teknolojiler, çalıştırma adımları, sınırlamalar, öğrenci bilgileri ve 4 adet ekran görüntüsü yer alıyor.
- [x] Sohbet mantığı ayrı bir servis sınıfında (`ChatServisi`) kapsüllendi ve anlamlı, aşamalı Git commit geçmişi oluşturuldu.
- [x] Uygulama derlenebilir ve farklı bilgisayarlarda doğrudan çalıştırılabilir şekilde doğrulandı.
