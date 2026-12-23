namespace SuSporKiralama.Business.Raporlar;

public enum HizliAralik { Bugun, Son7Gun, Son30Gun, BuAy, BuYil }

/// <summary>
/// Rapor aralığı; iki uç da dahildir. "Son 30 gün" bugün dahil 30 gündür, "Bu ay" ve "Bu yıl" bugün biter.
/// </summary>
public record TarihAraligi(DateOnly Baslangic, DateOnly Bitis)
{
    /// <summary>Saatli sorguların kullandığı [BaslangicZamani, BitisZamani) aralığı: bitiş gününün tamamı dahil.</summary>
    public DateTime BaslangicZamani => Baslangic.ToDateTime(TimeOnly.MinValue);

    /// <inheritdoc cref="BaslangicZamani"/>
    public DateTime BitisZamani => Bitis.AddDays(1).ToDateTime(TimeOnly.MinValue);

    public static TarihAraligi Olustur(HizliAralik aralik, DateOnly bugun) => new(aralik switch
    {
        HizliAralik.Bugun => bugun,
        HizliAralik.Son7Gun => bugun.AddDays(-6),
        HizliAralik.Son30Gun => bugun.AddDays(-29),
        HizliAralik.BuAy => new DateOnly(bugun.Year, bugun.Month, 1),
        HizliAralik.BuYil => new DateOnly(bugun.Year, 1, 1),
        _ => throw new ArgumentOutOfRangeException(nameof(aralik))
    }, bugun);
}
