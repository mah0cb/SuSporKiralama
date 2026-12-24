using SuSporKiralama.Entities;

namespace SuSporKiralama.Business.Servisler;

// Kiralama fişinin verisi: değiştirilemez record'lar. Tüm tutarlar burada hazır gelir, rapor hesap yapmaz.

/// <summary>
/// Tek kiralamanın fişi. Durum hangi belgenin basılacağını belirler: Rezerve → rezervasyon belgesi,
/// Aktif → teslim fişi, Tamamlandi → iade fişi.
/// UcretTahmini true ise (iade alınmamış) ücretler planlanan süreye göre tahmindir ve borç sayılmaz.
/// Depozito: rezervasyonda teslimde alınacak, sonrasında alınmış tutardır.
/// Personel: kiralamayı başlatan personel (iadeyi alan ayrıca tutulmaz).
/// </summary>
public record KiralamaFisi(
    int FisNo,
    KiralamaDurumu Durum,
    DateTime DuzenlenmeZamani,
    string IsletmeAdi,
    string IsletmeAdresi,
    string IsletmeTelefonu,
    string Musteri,
    string MusteriTelefonu,
    string Personel,
    DateTime Baslangic,
    DateTime PlanlananBitis,
    DateTime? GercekBitis,
    TimeSpan Sure,
    TimeSpan Gecikme,
    bool UcretTahmini,
    decimal KiralamaUcreti,
    decimal HasarToplami,
    decimal ToplamUcret,
    decimal Depozito,
    decimal DepozitoMahsubu,
    decimal IadeEdilenDepozito,
    decimal OdenenToplam,
    decimal KalanBorc,
    IReadOnlyList<FisEkipmani> Ekipmanlar,
    IReadOnlyList<FisHasari> Hasarlar,
    IReadOnlyList<FisOdemesi> Odemeler);

/// <summary>Tur: ekipmanın sınıf adı (ör. SupBoard); görünen adı arayüz verir.</summary>
public record FisEkipmani(string Kod, string Tur, string MarkaModel, TimeSpan Sure, decimal BirimUcret, decimal Ucret);

public record FisHasari(string Kod, string Aciklama, decimal Bedel);

public record FisOdemesi(DateTime Tarih, OdemeTipi Tip, decimal Tutar);
