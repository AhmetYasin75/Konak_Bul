using System.Text.Json.Serialization;

namespace Konak_Bul.Models.Api;

// Şehir arama cevabının en dış kabuğu:
// { "status": true, "message": "Success", "data": [ ... ] }
public class DestinationResponse
{
    [JsonPropertyName("status")]
    public bool Status { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    // "data" bir liste: içinde birden fazla DestinationItem var.
    [JsonPropertyName("data")]
    public List<DestinationItem> Data { get; set; } = new();
}