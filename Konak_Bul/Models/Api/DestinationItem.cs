using System.Text.Json.Serialization;

namespace Konak_Bul.Models.Api;

// Şehir arama cevabındaki "data" listesinin TEK bir elemanı.
// Örnek: Milan şehri, Milan Malpensa havalimanı, Duomo Milan vb.
public class DestinationItem
{
    // JSON'da alan adı "dest_id", C#'ta PascalCase yazıyoruz (DestId).
    // [JsonPropertyName] ikisini birbirine bağlar.
    // dest_id JSON'da tırnak içinde geliyor ("-121726"), bu yüzden string.
    [JsonPropertyName("dest_id")]
    public string DestId { get; set; } = string.Empty;

    // "city", "district", "airport", "landmark" gibi değerler gelir.
    // Otel aramada bunu da göndereceğiz.
    [JsonPropertyName("search_type")]
    public string SearchType { get; set; } = string.Empty;

    // Ekranda gösterilecek tam ad: "Milan, Lombardy, Italy"
    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("country")]
    public string? Country { get; set; }   // ? = boş (null) olabilir

    [JsonPropertyName("nr_hotels")]
    public int NrHotels { get; set; }
}