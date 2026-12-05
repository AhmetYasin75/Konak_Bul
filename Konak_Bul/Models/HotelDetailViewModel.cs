using Konak_Bul.Models.Api;

namespace Konak_Bul.Models;

// Detay sayfasına gönderilen paket.
public class HotelDetailViewModel
{
    // Kullanıcının aradığı bilgiler (tarih, kişi sayısı...)
    public HotelSearchRequest Search { get; set; } = new();

    // Otelin detayı: adres, özellikler, odalar (bulunamazsa null)
    public HotelDetailData? Detail { get; set; }

    // Açıklama metinleri (genel tanıtım + kurallar)
    public List<HotelDescriptionItem> Descriptions { get; set; } = new();
}