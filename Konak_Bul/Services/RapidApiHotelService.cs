using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Konak_Bul.Models;
using Konak_Bul.Models.Api;

namespace Konak_Bul.Services;

// Gerçek servis: RapidAPI üzerindeki Booking.com API'sine istek atar.
// Mock servisle aynı sözleşmeyi (IHotelApiService) karşıladığı için Controller fark etmez.
public class RapidApiHotelService : IHotelApiService
{
    // HttpClient: internete istek atan .NET sınıfı.
    // Program.cs'de BaseAddress (https://booking-com15.p.rapidapi.com/) ayarlanacak.
    private readonly HttpClient _http;

    // Host ve Key ayarları (appsettings.json ve secrets.json'dan gelir)
    private readonly RapidApiOptions _options;

    public RapidApiHotelService(HttpClient http, IOptions<RapidApiOptions> options)
    {
        _http = http;
        _options = options.Value;
    }

    // ---- Ortak yardımcı metot: 4 endpoint de bunu kullanır ----
    // path  : "api/v1/hotels/searchHotels" gibi yol
    // query : adrese eklenecek parametreler (?dest_id=...&adults=2 ...)
    // T     : cevabın çevrileceği C# sınıfı (DestinationResponse vb.)
    private async Task<T?> GetAsync<T>(string path, Dictionary<string, string?> query)
    {
        // Anahtar yoksa istek atmadan anlaşılır bir hata ver
        if (string.IsNullOrWhiteSpace(_options.Key))
        {
            throw new InvalidOperationException("RapidApi:Key ayarı bulunamadı. secrets.json dosyasını kontrol edin.");
        }

        // Değeri boş (null) olan parametreleri adrese ekleme
        var temizQuery = query
            .Where(k => !string.IsNullOrWhiteSpace(k.Value))
            .ToDictionary(k => k.Key, k => k.Value);

        // path + "?dest_id=...&adults=2" şeklinde tam adresi kur (özel karakterleri de düzgün kodlar)
        var url = QueryHelpers.AddQueryString(path, temizQuery);

        using var request = new HttpRequestMessage(HttpMethod.Get, url);

        // RapidAPI'nin istediği iki başlık: anahtar ve host
        request.Headers.Add("x-rapidapi-key", _options.Key);
        request.Headers.Add("x-rapidapi-host", _options.Host);

        using var response = await _http.SendAsync(request);

        // 4xx/5xx (hatalı anahtar, limit aşımı vb.) gelirse HttpRequestException fırlatır
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(json);
    }

    // Tarihi API'nin istediği biçime çevirir: 2027-01-10
    private static string? Tarih(DateTime? tarih) => tarih?.ToString("yyyy-MM-dd");

    // ---- 1) Şehir arama ----
    public async Task<List<DestinationItem>> SearchDestinationAsync(string query)
    {
        var response = await GetAsync<DestinationResponse>(
            "api/v1/hotels/searchDestination",
            new Dictionary<string, string?> { ["query"] = query });

        return response?.Data ?? new List<DestinationItem>();
    }

    // ---- 2) Otel arama ----
    public async Task<List<HotelItem>> SearchHotelsAsync(HotelSearchRequest request)
    {
        var query = new Dictionary<string, string?>
        {
            ["dest_id"] = request.DestId,
            // Şehir aramadan "city" geliyor, test ettiğimiz değer büyük harfli "CITY" idi
            ["search_type"] = (request.SearchType ?? "city").ToUpperInvariant(),
            ["arrival_date"] = Tarih(request.Checkin),
            ["departure_date"] = Tarih(request.Checkout),
            ["adults"] = request.Adults.ToString(),
            ["room_qty"] = request.Rooms.ToString(),
            ["currency_code"] = request.Currency,
            ["languagecode"] = "en-us"
        };

        // Çocuk yaşlarını SADECE kullanıcı çocuk girdiyse gönder ("0,17" gibi)
        if (request.Children > 0 && !string.IsNullOrWhiteSpace(request.ChildAges))
        {
            query["children_age"] = request.ChildAges;
        }

        var response = await GetAsync<HotelSearchResponse>("api/v1/hotels/searchHotels", query);

        return response?.Data?.Hotels ?? new List<HotelItem>();
    }

    // ---- 3) Otel detayı ----
    public async Task<HotelDetailData?> GetHotelDetailAsync(int hotelId, HotelSearchRequest request)
    {
        var query = new Dictionary<string, string?>
        {
            ["hotel_id"] = hotelId.ToString(),
            ["arrival_date"] = Tarih(request.Checkin),
            ["departure_date"] = Tarih(request.Checkout),
            ["adults"] = request.Adults.ToString(),
            ["room_qty"] = request.Rooms.ToString(),
            ["currency_code"] = request.Currency,
            ["languagecode"] = "en-us"
        };

        if (request.Children > 0 && !string.IsNullOrWhiteSpace(request.ChildAges))
        {
            query["children_age"] = request.ChildAges;
        }

        var response = await GetAsync<HotelDetailResponse>("api/v1/hotels/getHotelDetails", query);

        return response?.Data;
    }

    // ---- 4) Otel açıklamaları ----
    public async Task<List<HotelDescriptionItem>> GetHotelDescriptionAsync(int hotelId)
    {
        var response = await GetAsync<HotelDescriptionResponse>(
            "api/v1/hotels/getDescriptionAndInfo",
            new Dictionary<string, string?>
            {
                ["hotel_id"] = hotelId.ToString(),
                ["languagecode"] = "en-us"
            });

        return response?.Data ?? new List<HotelDescriptionItem>();
    }
}