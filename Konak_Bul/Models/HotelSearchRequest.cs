namespace Konak_Bul.Models;

// Arama formundan gelen bilgileri taşıyan sınıf.
// Form alanlarının name="" değerleri ile özellik adları aynı olmalı;
// MVC eşleştirmeyi büyük/küçük harfe bakmadan kendisi yapar.
public class HotelSearchRequest
{
    // Kullanıcının yazdığı şehir adı (örn. "Milan")
    public string Destination { get; set; } = string.Empty;

    // Şehir arama endpoint'inden bulacağımız kimlik (kullanıcı görmez, biz dolduracağız)
    public string? DestId { get; set; }
    public string? SearchType { get; set; }

    // Giriş / çıkış tarihi. DateTime? = boş bırakılabilir (kullanıcı girmeyebilir)
    public DateTime? Checkin { get; set; }
    public DateTime? Checkout { get; set; }

    // Kişi ve oda sayıları, varsayılan değerleriyle
    public int Adults { get; set; } = 2;
    public int Children { get; set; } = 0;
    public int Rooms { get; set; } = 1;

    // API çocuğun SAYISINI değil YAŞLARINI ister: "0,17" gibi, virgülle ayrılmış
    public string? ChildAges { get; set; }

    // Para birimi kodu: "EUR", "USD", "TRY"
    public string Currency { get; set; } = "EUR";
}