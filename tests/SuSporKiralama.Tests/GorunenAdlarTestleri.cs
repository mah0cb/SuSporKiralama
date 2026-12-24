using SuSporKiralama.Business;
using SuSporKiralama.Entities;

namespace SuSporKiralama.Tests;

public class GorunenAdlarTestleri
{
    [Theory]
    [InlineData(KiralamaDurumu.Tamamlandi, "Tamamlandı")]
    [InlineData(KiralamaDurumu.IptalEdildi, "İptal Edildi")]
    [InlineData(EkipmanDurumu.Musait, "Müsait")]
    [InlineData(EkipmanDurumu.HizmetDisi, "Hizmet Dışı")]
    [InlineData(Rol.Admin, "Yönetici")]
    [InlineData(Beden.XL, "XL")]
    public void Ad_TurkceAdiDoner(Enum deger, string beklenen) => Assert.Equal(beklenen, GorunenAdlar.Ad(deger));

    // Entities'e yeni bir enum değeri eklenip görünen adı unutulursa bu test yakalar.
    [Fact]
    public void Ad_TumEntityEnumlariIcinTanimli()
    {
        var degerler = typeof(Rol).Assembly.GetTypes().Where(t => t.IsEnum).SelectMany(t => Enum.GetValues(t).Cast<Enum>());

        Assert.All(degerler, d => Assert.NotEmpty(GorunenAdlar.Ad(d)));
    }
}
