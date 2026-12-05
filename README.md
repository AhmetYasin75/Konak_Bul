# KonakBul – Otel Arama Uygulaması

RapidAPI üzerindeki **Booking.com API** ile çalışan, ASP.NET Core MVC tabanlı otel arama uygulaması.
Hazır bir HTML/CSS temasını (Bootstrap 5) dinamik hale getirir: şehir ara, otelleri listele, otel detayını gör.

## Özellikler

- **Arama formu:** şehir, giriş/çıkış tarihi, yetişkin ve çocuk sayısı, oda sayısı, para birimi
- **Otel listesi:** her kartta isim, fotoğraf, puan, fiyat ve yıldız bilgisi
- **Otel detay sayfası:** adres, galeri, genel açıklama, özellikler, oda seçenekleri ve konaklama özeti (fiyat)
- **Hata yönetimi:** şehir bulunamadı, sonuç yok, geçersiz tarih, istek limiti dolması, ağ ve ayar hataları için kullanıcıya anlaşılır mesajlar
- **Yükleniyor durumu:** arama butonu gönderim sırasında kilitlenir ("Aranıyor...")
- **Mock / canlı API geçişi:** tek bir ayarla sahte veri ile gerçek API arasında geçiş

## Kullanılan API uç noktaları

Host: `booking-com15.p.rapidapi.com`

| Adım | Uç nokta | Ne için |
|---|---|---|
| 1 | `GET /api/v1/hotels/searchDestination` | Şehir adından `dest_id` bulma |
| 2 | `GET /api/v1/hotels/searchHotels` | `dest_id` ve form bilgileriyle otel listesi |
| 3 | `GET /api/v1/hotels/getHotelDetails` | `hotel_id` ile otel detayı (adres, özellikler, odalar, fiyat) |
| 3 | `GET /api/v1/hotels/getDescriptionAndInfo` | `hotel_id` ile açıklama metinleri |

## Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (isteğe bağlı) veya terminal
- Canlı API için: bir [RapidAPI](https://rapidapi.com) hesabı ve Booking.com API'sine (`booking-com15`) abonelik

## Nasıl çalıştırılır?

### Seçenek A – Anahtarsız, sahte (mock) veri ile

1. Repoyu klonlayın ve proje klasörüne girin.
2. `appsettings.json` dosyasında şu ayarı yapın:

   ```json
   "RapidApi": {
     "Host": "booking-com15.p.rapidapi.com",
     "UseMock": true
   }
   ```
3. Çalıştırın:

   ```bash
   dotnet run
   ```
4. Terminalde yazan adresi (örn. `https://localhost:7160`) tarayıcıda açın.

> Mock modda `MockData` klasöründeki kayıtlı JSON dosyaları okunur. Hangi şehri yazarsanız yazın **Milano** otelleri gelir.

### Seçenek B – Canlı API ile

1. RapidAPI'de Booking.com API'sine abone olun ve **X-RapidAPI-Key** değerinizi alın.
2. Anahtarı **User Secrets** ile kaydedin (anahtar koda ve GitHub'a girmez). Proje klasöründe:

   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "RapidApi:Key" "BURAYA_ANAHTARINIZ"
   ```

   Visual Studio'da: proje adına sağ tık → **Manage User Secrets** → şunu yazın:

   ```json
   {
     "RapidApi": {
       "Key": "BURAYA_ANAHTARINIZ"
     }
   }
   ```
3. `appsettings.json` içinde `"UseMock": false` olmalı.
4. `dotnet run` ile çalıştırıp şehir olarak `Milan` gibi bir **şehir adı** yazın.

> Anahtar tanımlı değilse uygulama çökmez; arama sayfasında "API ayarları eksik" uyarısı gösterir.

## Ücretsiz plan uyarısı

RapidAPI'deki ücretsiz (Basic) planda **ayda yaklaşık 20 istek** hakkı vardır (plan sayfasında "Hard Limit" olarak görünür). Bir otel listesi araması 2 istek, bir detay sayfası 2 istek harcar. Geliştirme sırasında bu yüzden kayıtlı JSON verisi (mock) kullanıldı. Limit dolarsa uygulama "İstek limiti doldu" mesajı gösterir.

## Proje yapısı

```
Konak_Bul/
├── Controllers/
│   ├── HomeController.cs        # Ana sayfa
│   └── HotelController.cs       # Liste ve detay (arama akışı burada)
├── Models/
│   ├── Api/                     # API cevaplarını karşılayan sınıflar
│   ├── HotelSearchRequest.cs    # Form bilgileri
│   ├── HotelListViewModel.cs
│   └── HotelDetailViewModel.cs
├── Services/
│   ├── IHotelApiService.cs      # Servis sözleşmesi (interface)
│   ├── RapidApiHotelService.cs  # Gerçek API'ye istek atan servis
│   ├── MockHotelApiService.cs   # MockData'dan okuyan sahte servis
│   └── RapidApiOptions.cs       # Host / Key ayarları
├── MockData/                    # Kayıtlı API cevapları (JSON)
├── Views/                       # Razor sayfaları (Home, Hotel, Shared)
└── wwwroot/css/                 # Sayfa stilleri
```

**Akış:** Form → `HotelController.HotelList` → `searchDestination` (dest_id) → `searchHotels` → liste.
Karta tıklanınca → `HotelController.HotelDetail` → `getHotelDetails` + `getDescriptionAndInfo` → detay.

Controller yalnızca `IHotelApiService` arayüzünü bilir. `Program.cs` içinde `UseMock` ayarına göre mock veya gerçek servis kaydedilir.

## Güvenlik

- API anahtarı repoda **yoktur**; yalnızca geliştiricinin bilgisayarındaki User Secrets içinde durur.
- `appsettings.json` içinde sadece gizli olmayan bilgiler (host, `UseMock`) bulunur.

## Bilinen sınırlamalar

- Liste sayfasındaki **filtre paneli ve sıralama** şimdilik yalnızca arayüzdür, çalışmaz.
- Sayfalama (`page_number`) kullanılmıyor; API'nin ilk sayfası gösterilir.
- Otelin kendi fotoğraf galerisi uç noktalarda bulunmadığı için galeri **oda fotoğraflarından** oluşur.
- Detay sayfasında yorum ve puan bilgisi yok (kullanılan uç noktalarda gelmiyor).
- Oda bazlı fiyat gelmediği için fiyat yalnızca "Konaklama Özeti" kutusunda gösterilir.
- Açıklama metinleri API'den İngilizce gelir.

## Teknolojiler

ASP.NET Core MVC (.NET 8), C#, Razor, Bootstrap 5, Bootstrap Icons, System.Text.Json, HttpClient, User Secrets
