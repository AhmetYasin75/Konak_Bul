using Konak_Bul.Services;
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();
// Servis kaydý: "IHotelApiService isteyene MockHotelApiService ver."
// Gerçek API'ye geçince sadece saðdaki sýnýf adýný deðiþtireceðiz.
// RapidAPI ayarlarýný (Host, Key, UseMock) "RapidApi" bölümünden okuyup RapidApiOptions'a doldur.
// Key, Development ortamýnda secrets.json'dan otomatik gelir.
builder.Services.Configure<RapidApiOptions>(builder.Configuration.GetSection("RapidApi"));

// Anahtar: true = sahte (mock) veri, false = gerçek API
var useMock = builder.Configuration.GetValue<bool>("RapidApi:UseMock");

if (useMock)
{
    // Mock: JSON dosyalarýný okur, istek hakký harcamaz
    builder.Services.AddScoped<IHotelApiService, MockHotelApiService>();
}
else
{
    // Gerçek: RapidAPI'ye istek atar.
    // AddHttpClient, HttpClient'ý doðru yönetir; BaseAddress ile tüm istekler bu adresten baþlar.
    builder.Services.AddHttpClient<IHotelApiService, RapidApiHotelService>(client =>
    {
        client.BaseAddress = new Uri("https://booking-com15.p.rapidapi.com/");
    });
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
