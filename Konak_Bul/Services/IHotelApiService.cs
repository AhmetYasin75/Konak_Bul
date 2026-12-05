using Konak_Bul.Models.Api;
using Konak_Bul.Models;

namespace Konak_Bul.Services;

// Sözleşme: "Otel API'siyle konuşan her sınıf bu metotları sağlamak zorundadır."
// Controller sadece bu interface'i tanır; arkada mock mu gerçek API mi olduğunu bilmez.
public interface IHotelApiService
{
    // Kullanıcının yazdığı şehir adına göre yer listesi getirir (dest_id buradan gelir).
    // Task = metot asenkron çalışır (ağ isteği beklerken uygulama donmaz).
    Task<List<DestinationItem>> SearchDestinationAsync(string query);

    // Form bilgilerine (tarih, kişi sayısı vb.) göre otel listesi getirir.
    Task<List<HotelItem>> SearchHotelsAsync(HotelSearchRequest request);

    // Tek bir otelin detayını getirir (adres, özellikler, odalar).
    // Tarih ve kişi sayısı da gerekiyor çünkü API fiyatı/müsaitliği buna göre verir.
    // Dönüş tipindeki "?" = otel bulunamazsa null dönebilir.
    Task<HotelDetailData?> GetHotelDetailAsync(int hotelId, HotelSearchRequest request);

    // Otelin açıklama metinlerini getirir (genel tanıtım + kurallar).
    Task<List<HotelDescriptionItem>> GetHotelDescriptionAsync(int hotelId);
}