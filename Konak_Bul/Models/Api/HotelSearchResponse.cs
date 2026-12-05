using System.Text.Json.Serialization;

namespace Konak_Bul.Models.Api;

// ---- Katman 1: En dış kabuk ----
// { "status": true, "data": { "hotels": [ ... ] } }
public class HotelSearchResponse
{
    [JsonPropertyName("status")]
    public bool Status { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("data")]
    public HotelSearchData? Data { get; set; }
}

// ---- Katman 2: "data" nesnesi ----
public class HotelSearchData
{
    // Otel listesi burada
    [JsonPropertyName("hotels")]
    public List<HotelItem> Hotels { get; set; } = new();
}

// ---- Katman 3: Listedeki TEK bir otel ----
public class HotelItem
{
    // Detay sayfası için kullanacağımız kimlik
    [JsonPropertyName("hotel_id")]
    public int HotelId { get; set; }

    // Otelin asıl bilgileri "property" adlı iç nesnede
    [JsonPropertyName("property")]
    public HotelProperty Property { get; set; } = new();
}

// ---- Katman 4: Otelin bilgileri ----
public class HotelProperty
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    // Puan: 8.3 gibi (yorum yoksa 0 gelebilir)
    [JsonPropertyName("reviewScore")]
    public double ReviewScore { get; set; }

    // "Very Good", "Excellent" gibi (yorum yoksa boş string)
    [JsonPropertyName("reviewScoreWord")]
    public string? ReviewScoreWord { get; set; }

    [JsonPropertyName("reviewCount")]
    public int ReviewCount { get; set; }

    // Yıldız sayısı (0 = yıldızsız / apart gibi)
    [JsonPropertyName("propertyClass")]
    public int PropertyClass { get; set; }

    // Fotoğraf adresleri; kartta ilkini kullanacağız
    [JsonPropertyName("photoUrls")]
    public List<string> PhotoUrls { get; set; } = new();

    [JsonPropertyName("priceBreakdown")]
    public PriceBreakdown? PriceBreakdown { get; set; }

    [JsonPropertyName("checkinDate")]
    public string? CheckinDate { get; set; }

    [JsonPropertyName("checkoutDate")]
    public string? CheckoutDate { get; set; }

    // Örn. "Milan"
    [JsonPropertyName("wishlistName")]
    public string? CityName { get; set; }
}

// ---- Katman 5: Fiyat bilgileri ----
public class PriceBreakdown
{
    // Asıl fiyat
    [JsonPropertyName("grossPrice")]
    public PriceValue? GrossPrice { get; set; }

    // Vergi ve ücretler (fiyata dahil değil)
    [JsonPropertyName("excludedPrice")]
    public PriceValue? ExcludedPrice { get; set; }

    // Üstü çizili eski fiyat (sadece indirimli otellerde var, o yüzden ? ile null olabilir)
    [JsonPropertyName("strikethroughPrice")]
    public PriceValue? StrikethroughPrice { get; set; }
}

// ---- Katman 6: Tek bir fiyat: tutar + para birimi ----
public class PriceValue
{
    [JsonPropertyName("value")]
    public double Value { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;
}