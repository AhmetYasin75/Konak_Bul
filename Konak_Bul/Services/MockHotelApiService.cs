using System.Text.Json;
using Konak_Bul.Models.Api;
using Konak_Bul.Models;

namespace Konak_Bul.Services;

// Sahte servis: API'ye gitmez, MockData klasöründeki JSON dosyasını okur.
// ": IHotelApiService" = "sözleşmeyi kabul ediyorum" demek.
public class MockHotelApiService : IHotelApiService
{
    // IWebHostEnvironment: projenin klasör yolunu öğrenmemizi sağlar.
    private readonly IWebHostEnvironment _env;

    // Constructor: ASP.NET bu nesneyi bize otomatik verir (Dependency Injection).
    public MockHotelApiService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<List<DestinationItem>> SearchDestinationAsync(string query)
    {
        // Dosyanın tam yolu: proje klasörü + MockData + dosya adı
        var path = Path.Combine(_env.ContentRootPath, "MockData", "destination-milan.json");

        // Dosyayı metin olarak oku (asenkron)
        var json = await File.ReadAllTextAsync(path);

        // JSON metnini DestinationResponse nesnesine çevir (deserialize)
        var response = JsonSerializer.Deserialize<DestinationResponse>(json);

        // Veri yoksa (null) boş liste dön, hata fırlatma
        // NOT: Mock olduğu için "query" ne yazılırsa yazılsın hep Milano döner.
        return response?.Data ?? new List<DestinationItem>();
    }

    public async Task<List<HotelItem>> SearchHotelsAsync(HotelSearchRequest request)
    {
        // Mock olduğu için "request" içindeki bilgileri kullanmıyoruz,
        // her zaman aynı dosyayı okuyoruz. Gerçek API'de bu bilgileri göndereceğiz.
        var path = Path.Combine(_env.ContentRootPath, "MockData", "hotels-milan.json");

        var json = await File.ReadAllTextAsync(path);

        // JSON'u HotelSearchResponse sınıfına çevir
        var response = JsonSerializer.Deserialize<HotelSearchResponse>(json);

        // response?.Data?.Hotels: herhangi biri null ise zincir null döner
        // ?? new List<HotelItem>(): null ise boş liste ver, hata fırlatma
        return response?.Data?.Hotels ?? new List<HotelItem>();
    }

    public async Task<HotelDetailData?> GetHotelDetailAsync(int hotelId, HotelSearchRequest request)
    {
        // Mock: hotelId ne olursa olsun hep aynı dosyayı okuyoruz
        var path = Path.Combine(_env.ContentRootPath, "MockData", "hotel-detail.json");
        var json = await File.ReadAllTextAsync(path);

        var response = JsonSerializer.Deserialize<HotelDetailResponse>(json);

        // "data" kısmını dön; dosya bozuksa null döner
        return response?.Data;
    }

    public async Task<List<HotelDescriptionItem>> GetHotelDescriptionAsync(int hotelId)
    {
        var path = Path.Combine(_env.ContentRootPath, "MockData", "hotel-description.json");
        var json = await File.ReadAllTextAsync(path);

        var response = JsonSerializer.Deserialize<HotelDescriptionResponse>(json);

        // Boşsa hata fırlatma, boş liste dön
        return response?.Data ?? new List<HotelDescriptionItem>();
    }
}