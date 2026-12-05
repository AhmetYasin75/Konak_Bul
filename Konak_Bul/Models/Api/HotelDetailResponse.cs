using System.Text.Json.Serialization;

namespace Konak_Bul.Models.Api;

// Katman 1: en dış kabuk { "status": true, "data": { ... } }
public class HotelDetailResponse
{
    [JsonPropertyName("status")]
    public bool Status { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("data")]
    public HotelDetailData? Data { get; set; }
}

// Katman 2: otelin detay bilgileri
public class HotelDetailData
{
    [JsonPropertyName("hotel_id")]
    public int HotelId { get; set; }

    [JsonPropertyName("hotel_name")]
    public string HotelName { get; set; } = string.Empty;

    // Adres parçaları: "Piazza Lima 2", "Stazione Centrale", "20124", "Milan"
    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("district")]
    public string? District { get; set; }

    [JsonPropertyName("zip")]
    public string? Zip { get; set; }

    [JsonPropertyName("city")]
    public string? City { get; set; }

    [JsonPropertyName("star_rating")]
    public int StarRating { get; set; }

    [JsonPropertyName("review_nr")]
    public int ReviewCount { get; set; }

    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    // Özellikler (havuz, wifi, otopark...) bu iç nesnenin içinde
    [JsonPropertyName("facilities_block")]
    public FacilitiesBlock? FacilitiesBlock { get; set; }

    // Oda seçenekleri listesi (fiyat/koşul bazlı)
    [JsonPropertyName("block")]
    public List<RoomOption> Block { get; set; } = new();

    // Oda detayları (açıklama, fotoğraf). Anahtar = oda kimliği ("8075437")
    // Dictionary = "anahtar → değer" sözlüğü
    [JsonPropertyName("rooms")]
    public Dictionary<string, RoomInfo> Rooms { get; set; } = new();

    // Toplam fiyat bilgisi (tüm konaklama için, vergiler ayrı)
    [JsonPropertyName("product_price_breakdown")]
    public DetailPriceBreakdown? PriceBreakdown { get; set; }
}

// Özellikler bloğu: { "name": "Most Popular Facilities", "facilities": [ {...}, {...} ] }
public class FacilitiesBlock
{
    [JsonPropertyName("facilities")]
    public List<Facility> Facilities { get; set; } = new();
}

public class Facility
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    // İkon adı (örn. "wifi", "pool"); Bootstrap ikonuna çevirmek istersek kullanırız
    [JsonPropertyName("icon")]
    public string? Icon { get; set; }
}

// Oda seçeneği: "Classic Single Room - Non-refundable" gibi
public class RoomOption
{
    [JsonPropertyName("room_id")]
    public long RoomId { get; set; }

    [JsonPropertyName("room_name")]
    public string RoomName { get; set; } = string.Empty;

    // Yemek planı: "Breakfast EUR 15" (bazı odalarda boş olabilir)
    [JsonPropertyName("mealplan")]
    public string? MealPlan { get; set; }

    // 1 = iade edilebilir, 0 = iade edilemez
    [JsonPropertyName("refundable")]
    public int Refundable { get; set; }

    // Maksimum kişi sayısı JSON'da tırnak içinde ("1") geliyor, o yüzden string
    [JsonPropertyName("max_occupancy")]
    public string? MaxOccupancy { get; set; }

    [JsonPropertyName("room_surface_in_m2")]
    public double? SurfaceM2 { get; set; }
}

// Oda detayı: açıklama ve fotoğraflar
public class RoomInfo
{
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("photos")]
    public List<RoomPhoto> Photos { get; set; } = new();
}

public class RoomPhoto
{
    // Büyük boy fotoğraf adresi
    [JsonPropertyName("url_max750")]
    public string? Url { get; set; }
}

// Detay fiyat bloğu. Liste sayfasında yazdığımız PriceValue sınıfını (value + currency) tekrar kullanıyoruz.
public class DetailPriceBreakdown
{
    // Vergiler hariç toplam fiyat (3 gece toplamı)
    [JsonPropertyName("gross_amount")]
    public PriceValue? GrossAmount { get; set; }

    // Gecelik ortalama fiyat
    [JsonPropertyName("gross_amount_per_night")]
    public PriceValue? PerNight { get; set; }

    // Fiyata dahil olmayan vergi ve ücretler (şehir vergisi, KDV)
    [JsonPropertyName("excluded_amount")]
    public PriceValue? ExcludedAmount { get; set; }
}