using System.IO;

namespace SuSporKiralama.UI.Altyapi;

/// <summary>
/// Uygulamanın dosya yazdığı kullanıcıya özel klasör. Kurulu uygulama Program Files altındadır ve
/// oraya yazamaz; bu yüzden loglar uygulama klasörüne değil %LocalAppData%\SuSporKiralama\logs'a yazılır.
/// </summary>
public static class KullaniciKlasoru
{
    public static string Loglar { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SuSporKiralama", "logs");
}
