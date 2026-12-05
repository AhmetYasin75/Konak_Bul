using Konak_Bul.Models.Api;

namespace Konak_Bul.Models;

// Liste sayfasına gönderilen paket: hem sonuçlar hem de kullanıcının aradığı bilgiler.
public class HotelListViewModel
{
    // Kullanıcının formda girdiği bilgiler (şehir, tarih, kişi sayısı...)
    public HotelSearchRequest Search { get; set; } = new();

    // API'den (şimdilik mock'tan) gelen otel listesi
    public List<HotelItem> Hotels { get; set; } = new();

    // Kullanıcıya gösterilecek hata/bilgi mesajı. null = sorun yok.
    public string? ErrorMessage { get; set; }
}