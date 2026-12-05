using System.Text.Json.Serialization;

namespace Konak_Bul.Models.Api;

// Açıklama endpoint'inin kabuğu: { "status": true, "data": [ {...}, {...} ] }
public class HotelDescriptionResponse
{
    [JsonPropertyName("status")]
    public bool Status { get; set; }

    [JsonPropertyName("data")]
    public List<HotelDescriptionItem> Data { get; set; } = new();
}

// Listedeki tek bir metin parçası
public class HotelDescriptionItem
{
    // 6 = genel tanıtım metni, 7 = kurallar/notlar
    // (metnin içeriğine bakarak çıkardım, API sayfasında resmi açıklaması yok)
    [JsonPropertyName("descriptiontype_id")]
    public int DescriptionTypeId { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
}