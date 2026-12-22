using SuSporKiralama.Entities;

namespace SuSporKiralama.Business.Servisler;

// Kayıt yapmadan hesaplanan önizlemeler: yalnızca veri taşıyan record'lar. Arayüz tutarları kendisi
// hesaplamaz, buradan gösterir.

/// <summary>
/// Seçilen ekipmanların tahmini ücreti ve depozitosu. KisiKapasitesi: seçilen teknelerin (SUP, kano)
/// taşıyabileceği toplam kişi.
/// </summary>
public record KiralamaOnizlemesi(decimal TahminiUcret, decimal ToplamDepozito, int KisiKapasitesi, int YelekSayisi)
{
    /// <summary>Her kişiye bir can yeleği düşmüyor. Bilgi amaçlıdır, kiralamayı engellemez.</summary>
    public bool YelekYetersiz => YelekSayisi < KisiKapasitesi;
}

/// <summary>İade şimdi alınsa oluşacak sonuç. OdenecekTutar: kiralama ücreti + depozitoyu aşan hasar.</summary>
public record IadeOnizlemesi(
    DateTime Baslangic,
    DateTime IadeZamani,
    TimeSpan Gecikme,
    decimal KiralamaUcreti,
    decimal HasarToplami,
    decimal DepozitoTutari,
    decimal DepozitoMahsubu,
    decimal IadeEdilecekDepozito,
    decimal OdenecekTutar,
    IReadOnlyList<IadeOnizlemeSatiri> Satirlar)
{
    public TimeSpan Sure => IadeZamani - Baslangic;
}

/// <summary>Tek ekipmanın iade ücreti (hasar hariç) ve iade sonrası durumu.</summary>
public record IadeOnizlemeSatiri(int KiralamaDetayId, decimal Ucret, EkipmanDurumu YeniDurum);
