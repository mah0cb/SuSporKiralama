using SuSporKiralama.Business.Servisler;
using SuSporKiralama.Entities;
using SuSporKiralama.UI.Altyapi;

namespace SuSporKiralama.UI.Raporlar;

// Raporun bağlandığı alanlar: fiş verisinin okunur metinlere çevrilmiş hali (bkz. Ekranlar/Satirlar.cs).
// Tutarlar olduğu gibi aktarılır, para biçimini rapor verir.

public sealed record FisGorunumu(
    string Baslik, int FisNo, string DuzenlenmeZamani, string IsletmeAdi, string IsletmeIletisim,
    string Musteri, string MusteriTelefonu, string Personel, string Durum,
    string Baslangic, string PlanlananBitis, string GercekBitisBasligi, string GercekBitis,
    string SureBasligi, string Sure, string Gecikme,
    string UcretBasligi, string DepozitoBasligi,
    decimal KiralamaUcreti, decimal HasarToplami, decimal ToplamUcret,
    decimal Depozito, decimal DepozitoMahsubu, decimal IadeEdilenDepozito, decimal OdenenToplam, decimal KalanBorc,
    List<FisEkipmanSatiri> Ekipmanlar, List<FisHasari> Hasarlar, List<FisOdemeSatiri> Odemeler)
{
    public static FisGorunumu Olustur(KiralamaFisi f) => new(
        Metinler.FisBasligi(f.Durum), f.FisNo, f.DuzenlenmeZamani.ToString("g"),
        f.IsletmeAdi, string.Join(" · ", new[] { f.IsletmeAdresi, f.IsletmeTelefonu }.Where(m => m.Length > 0)),
        f.Musteri, f.MusteriTelefonu, f.Personel, Metinler.Ad(f.Durum),
        f.Baslangic.ToString("g"), f.PlanlananBitis.ToString("g"),
        f.GercekBitis is null ? "" : "Gerçek iade", f.GercekBitis?.ToString("g") ?? "",
        f.GercekBitis is null ? "Planlanan süre" : "Kullanım süresi", Metinler.Sure(f.Sure), Metinler.Sure(f.Gecikme),
        f.UcretTahmini ? "Tahmini Ücret" : "Ücret",
        f.Durum == KiralamaDurumu.Rezerve ? "Teslimde alınacak depozito" : "Alınan depozito",
        f.KiralamaUcreti, f.HasarToplami, f.ToplamUcret,
        f.Depozito, f.DepozitoMahsubu, f.IadeEdilenDepozito, f.OdenenToplam, f.KalanBorc,
        f.Ekipmanlar.Select(e => new FisEkipmanSatiri(
            e.Kod, Metinler.TurAdi(e.Tur), e.MarkaModel, Metinler.Sure(e.Sure), e.BirimUcret, e.Ucret)).ToList(),
        f.Hasarlar.ToList(),
        f.Odemeler.Select(o => new FisOdemeSatiri(o.Tarih.ToString("g"), Metinler.Ad(o.Tip), o.Tutar)).ToList());
}

public sealed record FisEkipmanSatiri(string Kod, string Tur, string MarkaModel, string Sure, decimal BirimUcret, decimal Ucret);

public sealed record FisOdemeSatiri(string Tarih, string Tip, decimal Tutar);
