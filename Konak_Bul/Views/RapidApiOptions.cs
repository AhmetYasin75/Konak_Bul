namespace Konak_Bul.Services;

// RapidAPI ayarlarını taşıyan sınıf.
// Host   -> appsettings.json'dan gelir (gizli değil)
// Key    -> secrets.json'dan gelir (gizli, GitHub'a gitmez)
// Özellik adları ayar dosyalarındaki "RapidApi" bloğundaki adlarla aynı olmalı.
public class RapidApiOptions
{
    public string Host { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
}