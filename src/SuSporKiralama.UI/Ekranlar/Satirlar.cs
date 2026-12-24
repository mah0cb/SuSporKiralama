using SuSporKiralama.Business.Oneri;
using System.Globalization;
using SuSporKiralama.Business.Raporlar;
using SuSporKiralama.Entities;
using SuSporKiralama.Entities.Soyut;
using SuSporKiralama.UI.Altyapi;

namespace SuSporKiralama.UI.Ekranlar;

// Liste ekranlarındaki grid'lere entity'nin kendisi değil, bu salt okunur satırlar bağlanır:
// grid yalnızca gösterilecek alanları görür (ör. personelin şifre hash'i hiç yer almaz),
// enum'lar ve türe özel bilgiler okunabilir metin olarak gelir. Id gizli sütundur; işlemler Id ile yapılır.

// DurumDegeri grid'de sütun olarak yok; Durum Değiştir penceresinde mevcut durumu seçili getirmek için.
public sealed record EkipmanSatiri(int Id, string Kod, string Tur, string Marka, string Model, string Durum,
    decimal BirimUcret, decimal Depozito, string Ozellikler, EkipmanDurumu DurumDegeri)
{
    public static EkipmanSatiri Olustur(Ekipman e) => new(e.Id, e.Kod, Metinler.TurAdi(e), e.Marka, e.Model,
        Metinler.Ad(e.Durum), e.BirimUcret, e.DepozitoTutari, Metinler.Ozellikler(e), e.Durum);
}

public sealed record MusteriSatiri(int Id, string AdSoyad, string Telefon, string? Eposta, string Deneyim,
    bool Aktif, DateTime KayitTarihi)
{
    public static MusteriSatiri Olustur(Musteri m) => new(m.Id, m.AdSoyad, m.Telefon, m.Eposta,
        Metinler.Ad(m.DeneyimSeviyesi), m.AktifMi, m.OlusturmaTarihi);
}

public sealed record PersonelSatiri(int Id, string AdSoyad, string KullaniciAdi, string Rol, bool Aktif)
{
    public static PersonelSatiri Olustur(Personel p) => new(p.Id, p.AdSoyad, p.KullaniciAdi, Metinler.Ad(p.Rol), p.AktifMi);
}

// Detaylar, Hasarlar ve Odemeler seçili kiralamanın alt panelinde gösterilir.
public sealed record KiralamaSatiri(int Id, string Musteri, DateTime Baslangic, DateTime PlanlananBitis,
    DateTime? GercekBitis, string Durum, string Ekipmanlar, decimal? ToplamUcret, decimal Odenen, decimal KalanBorc,
    decimal Depozito, string DepozitoDurumu, KiralamaDurumu DurumDegeri, List<KiralamaEkipmanSatiri> Detaylar,
    List<HasarSatiri> Hasarlar, List<OdemeSatiri> Odemeler)
{
    /// <summary>Planlanan bitişi geçmiş aktif kiralamanın Durum sütunundaki adı (ayrı bir durum değildir).</summary>
    public const string Gecikmis = "Gecikmiş";

    public static KiralamaSatiri Olustur(Kiralama k, DateTime simdi) => new(k.Id, k.Musteri.AdSoyad, k.BaslangicZamani,
        k.PlanlananBitisZamani, k.GercekBitisZamani,
        k.Durum == KiralamaDurumu.Aktif && k.GecikmeSuresi(simdi) > TimeSpan.Zero ? Gecikmis : Metinler.Ad(k.Durum),
        string.Join(", ", k.Detaylar.Select(d => d.Ekipman.Kod)), k.ToplamUcret, k.OdenenTutar, k.KalanBorc,
        k.DepozitoTutari, Metinler.Ad(k.DepozitoDurumu), k.Durum,
        k.Detaylar.Select(KiralamaEkipmanSatiri.Olustur).ToList(),
        k.Detaylar.SelectMany(d => d.HasarKayitlari, HasarSatiri.Olustur).ToList(),
        k.Odemeler.OrderBy(o => o.OdemeTarihi).Select(OdemeSatiri.Olustur).ToList());
}

public sealed record KiralamaEkipmanSatiri(string Kod, string Tur, string MarkaModel, decimal BirimUcret, decimal? Ucret)
{
    public static KiralamaEkipmanSatiri Olustur(KiralamaDetay d) => new(d.Ekipman.Kod, Metinler.TurAdi(d.Ekipman),
        $"{d.Ekipman.Marka} {d.Ekipman.Model}", d.UygulananBirimUcret, d.HesaplananUcret);
}

public sealed record HasarSatiri(string Kod, string Aciklama, decimal Bedel, DateTime Tarih)
{
    public static HasarSatiri Olustur(KiralamaDetay d, HasarKaydi h) => new(d.Ekipman.Kod, h.Aciklama, h.HasarBedeli, h.KayitTarihi);
}

public sealed record OdemeSatiri(DateTime Tarih, decimal Tutar, string Tip, string? Aciklama)
{
    public static OdemeSatiri Olustur(Odeme o) => new(o.OdemeTarihi, o.Tutar, Metinler.Ad(o.OdemeTipi), o.Aciklama);
}

/// <summary>Kiralama formundaki seçilebilir ekipman; Secili'yi grid'in işaret kutusu değiştirir.</summary>
public sealed class MusaitEkipmanSatiri
{
    public required int Id { get; init; }
    public required string Kod { get; init; }
    public required string Tur { get; init; }
    public required string MarkaModel { get; init; }
    public required string Ozellikler { get; init; }
    public required decimal BirimUcret { get; init; }
    public required decimal Depozito { get; init; }
    public bool Secili { get; set; }

    public static MusaitEkipmanSatiri Olustur(Ekipman e) => new()
    {
        Id = e.Id,
        Kod = e.Kod,
        Tur = Metinler.TurAdi(e),
        MarkaModel = $"{e.Marka} {e.Model}",
        Ozellikler = Metinler.Ozellikler(e),
        BirimUcret = e.BirimUcret,
        Depozito = e.DepozitoTutari
    };
}

/// <summary>Öneri ekranındaki önerilen ekipman.</summary>
public sealed record OneriSatiri(string Kod, string Tur, string Ozellikler, decimal TahminiUcret, decimal Depozito)
{
    public static OneriSatiri Olustur(OnerilenEkipman e) => new(
        e.Kod, Metinler.TurAdi(e.Tur), Metinler.Ozellikler(e.Ozet), e.TahminiUcret, e.Depozito);
}

/// <summary>İade formundaki ekipman satırı: hasar alanlarını kullanıcı girer, ücret ve durum önizlemeden gelir.</summary>
public sealed class IadeSatiri
{
    private bool _hasarli;

    public required int KiralamaDetayId { get; init; }
    public required string Kod { get; init; }
    public required string Tur { get; init; }

    public bool Hasarli
    {
        get => _hasarli;
        set
        {
            _hasarli = value;
            if (!value) // işaret kalkınca girilmiş hasar bilgisi de silinir
            {
                Aciklama = null;
                Bedel = null;
            }
        }
    }

    public string? Aciklama { get; set; }
    public decimal? Bedel { get; set; }
    public decimal Ucret { get; set; }
    public string YeniDurum { get; set; } = "";

    public static IadeSatiri Olustur(KiralamaDetay d) => new()
    {
        KiralamaDetayId = d.Id,
        Kod = d.Ekipman.Kod,
        Tur = Metinler.TurAdi(d.Ekipman)
    };
}

// --- Dashboard grafikleri: değerler rapordan aynen gelir, burada yalnızca görünen metinler hazırlanır ---

public sealed record GunlukGelirSatiri(DateTime Tarih, decimal Tutar)
{
    public static GunlukGelirSatiri Olustur(GunlukGelir g) => new(g.Tarih.ToDateTime(TimeOnly.MinValue), g.Tutar);
}

public sealed record AylikGelirSatiri(string Ay, decimal Tutar)
{
    public static AylikGelirSatiri Olustur(AylikGelir a) =>
        new(CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(a.Ay), a.Tutar);
}

public sealed record EnCokKiralananSatiri(string Kod, int KiralanmaSayisi, string Ipucu)
{
    public static EnCokKiralananSatiri Olustur(EkipmanKiralamaIstatistigi e) => new(e.Kod, e.KiralanmaSayisi,
        $"{e.Kod} ({Metinler.TurAdi(e.Tur)})\nKiralanma: {e.KiralanmaSayisi}\n" +
        $"Toplam süre: {Metinler.Sure(e.ToplamSure)}\nKiralama ücreti: {e.KiralamaUcreti:c2}");
}

public sealed record DolulukSatiri(string Tur, double Oran, string Ipucu)
{
    public static DolulukSatiri Olustur(DolulukOrani d) => new(Metinler.TurAdi(d.Tur), d.Oran,
        $"{Metinler.TurAdi(d.Tur)}: {d.Oran:p1}\n{d.EkipmanSayisi} ekipman, {d.KiralananSaat:n1} saat kiralandı\n" +
        $"Ekipman başına açık süre: {d.AcikSaat:n0} saat");
}
