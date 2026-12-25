using SuSporKiralama.UI.Altyapi;

namespace SuSporKiralama.Tests;

public class KullaniciKlasoruTestleri
{
    [Fact]
    public void Loglar_UygulamaKlasorundeDegil_KullanicininLocalAppDatasindadir()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        Assert.Equal(Path.Combine(localAppData, "SuSporKiralama", "logs"), KullaniciKlasoru.Loglar);
        Assert.False(KullaniciKlasoru.Loglar.StartsWith(AppContext.BaseDirectory, StringComparison.OrdinalIgnoreCase));
    }
}
