# Webb Office — Kurulum Rehberi

## Proje Yapısı
```
Webb Office/
├── database/
│   └── init.sql             ← MySQL tablo scripti
├── WebbOffice.API/          ← ASP.NET Core 9 Web API
│   ├── Controllers/
│   │   └── DocumentsController.cs
│   ├── Data/
│   │   └── WebbOfficeDbContext.cs
│   ├── Models/
│   │   └── SavedDocument.cs
│   ├── Program.cs
│   └── appsettings.json     ← MySQL bağlantı bilgisi buraya!
└── frontend/
    └── index.html           ← Tarayıcıda aç
```

---

## 1. MySQL Kurulumu

MySQL çalışıyor olmalı. Aşağıdaki SQL scriptini çalıştırın:

```bash
mysql -u root -p < database/init.sql
```

---

## 2. Backend Konfigürasyonu

`WebbOffice.API/appsettings.json` dosyasını açın ve MySQL şifrenizi girin:

```json
"DefaultConnection": "Server=localhost;Port=3306;Database=WebbOfficeDB;User=root;Password=BURAYA_SIFRENIZI_YAZIN;"
```

---

## 3. API'yi Başlatın

```bash
cd WebbOffice.API
dotnet run
```

API `http://localhost:5000` adresinde çalışır.
Swagger UI: `http://localhost:5000/swagger`

---

## 4. Frontend'i Açın

`frontend/index.html` dosyasını doğrudan tarayıcıda açın.

> **Önemli:** API çalışmadan da editör açılır, sadece kayıt işlemi API'ye bağlıdır.

---

## API Endpoint'leri

| Method | URL                       | Açıklama                     |
|--------|---------------------------|------------------------------|
| POST   | `/api/documents`          | Yeni doküman kaydet          |
| GET    | `/api/documents`          | Tüm dokümanları listele      |
| GET    | `/api/documents/{id}`     | Tek doküman getir            |

---

## Klavye Kısayolları

| Kısayol     | İşlem            |
|-------------|------------------|
| `Ctrl + S`  | Dokümanı Kaydet  |
