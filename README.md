# Webb Office — Modern Doküman Editörü ve Kurulum Rehberi

Webb Office; modern, tarayıcı tabanlı, göz alıcı karanlık arayüze (glassmorphic dark theme) sahip, Quill.js rich-text altyapısı ve ASP.NET Core 9 Web API backend'i ile güçlendirilmiş premium bir ofis uygulamasıdır.

---

## 🚀 Öne Çıkan Özellikler

*   **Zengin Metin Editörü:** Quill.js entegrasyonu ile gelişmiş başlıklar, fontlar, listeler, blok alıntılar, kod blokları, renk seçimleri ve görseller.
*   **Gelişmiş Çoklu Format İndirme (Multi-Format Export):**
    *   **PDF Belgesi (.pdf):** `html2pdf.js` kütüphanesi ile stil bütünlüğü bozulmadan anında sayfa formatlı PDF çıktısı.
    *   **Word Belgesi (.docx):** Microsoft Word uyumlu standart OpenXML yapısı ile stilleri korunmuş `.doc`/`.docx` indirme seçeneği.
    *   **HTML Sayfası (.html):** Tüm stil ve fontların gömülü olduğu, bağımsız ve tam duyarlı (responsive) web sayfası.
    *   **Düz Metin (.txt):** Editördeki içeriğin saf düz metin hali.
*   **API & İstemci Bağımsızlığı (Resilient Startup):** Veritabanı (MySQL) kapalı veya şifresi henüz ayarlanmamış olsa bile Web API sunucusu hata vermeden ayağa kalkar, Swagger UI ve tüm rotalar aktif kalır. İstemci tarafı "offline-first" yaklaşımıyla tüm dışa aktarma fonksiyonlarını yerel olarak gerçekleştirmeye devam eder.
*   **Karakter ve Kelime Sayacı:** Gerçek zamanlı yazım takibi.
*   **Ctrl+S Kısayolu:** Hızlı ve kolay doküman kaydetme deneyimi.

---

## 📁 Proje Klasör Yapısı

```text
Webb Office/
├── database/
│   └── init.sql             ← MySQL tablo şeması scripti
├── WebbOffice.API/          ← ASP.NET Core 9 Web API (Backend)
│   ├── Controllers/
│   │   └── DocumentsController.cs  ← CRUD ve Export endpoint'leri
│   ├── Data/
│   │   └── WebbOfficeDbContext.cs  ← MySQL DB Bağlantı Sınıfı
│   ├── Models/
│   │   └── SavedDocument.cs        ← Doküman Modeli ve Kolon Yapısı
│   ├── Program.cs           ← CORS, Swagger ve Resilient Hata Yönetimi
│   └── appsettings.json     ← Veritabanı Bağlantı Bilgisi
└── frontend/
    └── index.html           ← Şık Arayüz, Editör ve İstemci Mantığı
```

---

## 🛠️ Başka Bir Bilgisayarda Kurulum ve Çalıştırma

Uygulamayı sıfır hata ile başka bir bilgisayarda ayağa kaldırmak için aşağıdaki adımları sırasıyla uygulayabilirsiniz:

### 1. Veritabanı Kurulumu (MySQL)
Yerel MySQL sunucunuzda aşağıdaki SQL scriptini çalıştırarak veritabanı şemasını ve tablosunu oluşturun:

```bash
mysql -u root -p < database/init.sql
```

### 2. Backend Bağlantı Ayarları
`WebbOffice.API/appsettings.json` dosyasını açarak yerel MySQL şifrenizi ilgili alana girin:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=WebbOfficeDB;User=root;Password=SIFRENIZ;"
}
```
> 💡 **Not:** Şifreniz yanlış veya MySQL kapalı olsa dahi Web API çökmeden ayağa kalkacak, yerel olarak dosya indirme/dışa aktarma fonksiyonları çalışmaya devam edecektir.

### 3. Web API'yi Başlatın
API projesinin dizinine girin ve sunucuyu başlatın:

```bash
cd WebbOffice.API
dotnet run --urls "http://localhost:5000"
```
*   **Web API Adresi:** `http://localhost:5000`
*   **Swagger API Test Arayüzü:** [http://localhost:5000/swagger](http://localhost:5000/swagger)

### 4. Frontend (Arayüz) Sunucusunu Başlatın
Tarayıcılarda `file://` protokolü kaynaklı güvenlik ve CORS kısıtlamalarını aşmak için frontend klasörünü yerel bir web sunucusu olarak çalıştırmanız tavsiye edilir:

```bash
cd frontend
python -m http.server 8080
```
Tarayıcınızdan **[http://localhost:8080](http://localhost:8080)** adresine giderek Webb Office'i anında kullanmaya başlayabilirsiniz!

---

## 🔌 API Endpoint'leri

| Metot | Uç Nokta (URL) | Açıklama |
| :--- | :--- | :--- |
| **POST** | `/api/documents` | Editördeki dokümanı veritabanına kaydeder. |
| **GET** | `/api/documents` | Kaydedilmiş tüm dokümanları listeler. |
| **GET** | `/api/documents/{id}` | Belirli bir dokümanı yükler. |
| **GET** | `/api/documents/{id}/export?format={txt\|html\|docx\|pdf}` | Dokümanı sunucu tarafında belirtilen formatta dışa aktarır. |

---

## ⌨️ Klavye Kısayolları

| Kısayol | Gerçekleşen İşlem |
| :--- | :--- |
| `Ctrl + S` / `⌘ + S` | Dokümanı Veritabanına Kaydeder / Günceller. |

---

## 📸 Proje Görseli

<img width="1918" height="881" alt="Ekran görüntüsü 2026-05-19 001648" src="https://github.com/user-attachments/assets/1fe2fcc3-2e0a-4e22-9f32-088bef57ea6f" />
