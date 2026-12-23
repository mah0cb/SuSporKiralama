using SuSporKiralama.Business.Raporlar;

namespace SuSporKiralama.Tests;

public class TarihAraligiTestleri
{
    [Theory]
    [InlineData(HizliAralik.Bugun, "2026-03-15")]
    [InlineData(HizliAralik.Son7Gun, "2026-03-09")]
    [InlineData(HizliAralik.Son30Gun, "2026-02-14")] // bugün dahil 30 gün, Şubat 28 çeker
    [InlineData(HizliAralik.BuAy, "2026-03-01")]
    [InlineData(HizliAralik.BuYil, "2026-01-01")]
    public void HizliAralik_BugunBiter(HizliAralik hizli, string baslangic)
    {
        var bugun = new DateOnly(2026, 3, 15);

        Assert.Equal(new TarihAraligi(DateOnly.Parse(baslangic), bugun), TarihAraligi.Olustur(hizli, bugun));
    }

    [Fact]
    public void Zamanlar_BitisGununuTamamenKapsar()
    {
        var aralik = new TarihAraligi(new DateOnly(2026, 12, 30), new DateOnly(2026, 12, 31));

        Assert.Equal(new DateTime(2026, 12, 30), aralik.BaslangicZamani);
        Assert.Equal(new DateTime(2027, 1, 1), aralik.BitisZamani);
    }
}
