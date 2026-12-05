using Microsoft.AspNetCore.Mvc;
using Konak_Bul.Services;
using Konak_Bul.Models;
using Konak_Bul.Models.Api;

namespace Konak_Bul.Controllers;

public class HotelController : Controller
{
    private readonly IHotelApiService _hotelApi;

    // ILogger: hataları Visual Studio'nun Output penceresine yazar (kullanıcı görmez, biz görürüz).
    private readonly ILogger<HotelController> _logger;

    public HotelController(IHotelApiService hotelApi, ILogger<HotelController> logger)
    {
        _hotelApi = hotelApi;
        _logger = logger;
    }

    

    // Form gönderilince çalışacak asıl metot (otel listesi).
    public async Task<IActionResult> HotelList(HotelSearchRequest request)
    {
        var oteller = new List<HotelItem>();
        string? hata = null;

        // ---- Önce formu kontrol et: hatalıysa API'ye hiç istek atma (hak harcama) ----
        if (!request.Checkin.HasValue || !request.Checkout.HasValue)
        {
            hata = "Lütfen giriş ve çıkış tarihini seçin.";
        }
        else if (request.Checkout.Value <= request.Checkin.Value)
        {
            hata = "Çıkış tarihi, giriş tarihinden sonra olmalıdır.";
        }
        else if (string.IsNullOrWhiteSpace(request.DestId) && string.IsNullOrWhiteSpace(request.Destination))
        {
            hata = "Lütfen bir şehir adı girin.";
        }

        if (hata == null)
        {
            try
            {
                // ADIM 1 (Location Search): dest_id yoksa şehir adından bul
                if (string.IsNullOrWhiteSpace(request.DestId))
                {
                    var yerler = await _hotelApi.SearchDestinationAsync(request.Destination);

                    var secilen = yerler.FirstOrDefault(y => y.SearchType == "city")
                                  ?? yerler.FirstOrDefault();

                    if (secilen != null)
                    {
                        request.DestId = secilen.DestId;
                        request.SearchType = secilen.SearchType;
                    }
                }

                if (string.IsNullOrWhiteSpace(request.DestId))
                {
                    // Şehir bulunamadı: otel aramasına gitme
                    hata = "\"" + request.Destination + "\" için bir şehir bulunamadı. Yazımı kontrol edip tekrar deneyin.";
                }
                else
                {
                    // ADIM 2 (Hotel Search)
                    oteller = await _hotelApi.SearchHotelsAsync(request);

                    if (oteller.Count == 0)
                    {
                        hata = "Bu şehir ve tarihler için uygun otel bulunamadı.";
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                // API'den hata kodu geldi ya da internet yok
                _logger.LogError(ex, "Otel arama sırasında API hatası");
                hata = ApiHataMesaji(ex);
            }
            catch (InvalidOperationException ex)
            {
                // Örn. secrets.json'da anahtar yok
                _logger.LogError(ex, "Otel arama ayar hatası");
                hata = "API ayarları eksik. Lütfen yöneticiyle iletişime geçin.";
            }
            catch (Exception ex)
            {
                // Beklenmeyen diğer hatalar (örn. bozuk JSON)
                _logger.LogError(ex, "Otel arama sırasında beklenmeyen hata");
                hata = "Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyin.";
            }
        }

        var model = new HotelListViewModel
        {
            Search = request,
            Hotels = oteller,
            ErrorMessage = hata
        };

        return View(model);
    }

    // Otel detay sayfası. Adres örneği: /Hotel/HotelDetail/80754?checkin=2027-01-10&...
    public async Task<IActionResult> HotelDetail(int id, HotelSearchRequest request)
    {
        // Tarihler yoksa API'ye istek atma (detay endpoint'inde tarih zorunlu, hak harcamayalım)
        if (!request.Checkin.HasValue || !request.Checkout.HasValue)
        {
            return View("DetailError", "Otel detayı için giriş ve çıkış tarihi gerekli. Lütfen aramayı yeniden yapın.");
        }

        try
        {
            var detay = await _hotelApi.GetHotelDetailAsync(id, request);
            var aciklamalar = await _hotelApi.GetHotelDescriptionAsync(id);

            // Otel bulunamadıysa 404 yerine anlaşılır mesaj göster
            if (detay == null)
            {
                return View("DetailError", "Bu otel için detay bilgisi bulunamadı.");
            }

            var model = new HotelDetailViewModel
            {
                Search = request,
                Detail = detay,
                Descriptions = aciklamalar
            };

            return View(model);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Otel detayı alınırken API hatası");
            return View("DetailError", ApiHataMesaji(ex));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Otel detayı ayar hatası");
            return View("DetailError", "API ayarları eksik. Lütfen yöneticiyle iletişime geçin.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Otel detayı alınırken beklenmeyen hata");
            return View("DetailError", "Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyin.");
        }
    }

    // HTTP hata koduna göre kullanıcıya anlaşılır mesaj üretir.
    private static string ApiHataMesaji(HttpRequestException ex)
    {
        return ex.StatusCode switch
        {
            System.Net.HttpStatusCode.TooManyRequests => "İstek limiti doldu. Lütfen biraz bekleyip tekrar deneyin.",
            System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden
                => "Otel servisine erişim reddedildi (API anahtarı veya abonelik sorunu).",
            null => "Otel servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.",
            _ => "Otel servisinden hata cevabı alındı. Lütfen daha sonra tekrar deneyin."
        };
    }
}