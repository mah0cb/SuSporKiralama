using Microsoft.EntityFrameworkCore;
using SuSporKiralama.Business.Guvenlik;
using SuSporKiralama.Business.Istisnalar;
using SuSporKiralama.Business.Raporlar;
using SuSporKiralama.DataAccess.Repository;
using SuSporKiralama.Entities;

namespace SuSporKiralama.Business.Servisler;

/// <summary>
/// Kiralama fişinin verisini hazırlar. Kesinleşmiş tutarlar entity'den aynen alınır; iadesi alınmamış
/// kiralamada ücret, iadedeki kuralla (UcretHesapla ve uygulanan birim ücret) planlanan süre için tahmin edilir.
/// </summary>
public class FisServisi(
    IRepository<Kiralama> kiralamaRepository,
    IsletmeAyarlari isletme,
    IYetkiServisi yetki,
    TimeProvider zaman) : IFisServisi
{
    public KiralamaFisi FisGetir(int kiralamaId)
    {
        yetki.YetkiKontrol(Islem.KiralamaIslemleri);

        // Yalnızca okunur; Query takipsiz olduğu için nesneler DbContext'te birikmez.
        var kiralama = kiralamaRepository.Query()
            .Include(k => k.Musteri)
            .Include(k => k.Personel)
            .Include(k => k.Detaylar).ThenInclude(d => d.Ekipman)
            .Include(k => k.Detaylar).ThenInclude(d => d.HasarKayitlari)
            .Include(k => k.Odemeler)
            .SingleOrDefault(k => k.Id == kiralamaId)
            ?? throw new KayitBulunamadiException("Kiralama", kiralamaId);
        if (kiralama.Durum == KiralamaDurumu.IptalEdildi)
            throw new IslemYapilamazException("İptal edilmiş kiralamanın fişi düzenlenemez.");

        var simdi = zaman.GetLocalNow().DateTime;
        var tahmini = kiralama.Durum != KiralamaDurumu.Tamamlandi;
        var sure = (kiralama.GercekBitisZamani ?? kiralama.PlanlananBitisZamani) - kiralama.BaslangicZamani;

        var detaylar = kiralama.Detaylar.OrderBy(d => d.Id).ToList();
        var ekipmanlar = detaylar.ConvertAll(d => new FisEkipmani(
            d.Ekipman.Kod,
            d.Ekipman.GetType().Name,
            $"{d.Ekipman.Marka} {d.Ekipman.Model}",
            sure,
            d.UygulananBirimUcret,
            d.HesaplananUcret ?? d.Ekipman.UcretHesapla(sure, d.UygulananBirimUcret)));
        var kiralamaUcreti = ekipmanlar.Sum(e => e.Ucret);

        return new KiralamaFisi(
            kiralama.Id,
            kiralama.Durum,
            simdi,
            isletme.Ad,
            isletme.Adres,
            isletme.Telefon,
            kiralama.Musteri.AdSoyad,
            kiralama.Musteri.Telefon,
            kiralama.Personel.AdSoyad,
            kiralama.BaslangicZamani,
            kiralama.PlanlananBitisZamani,
            kiralama.GercekBitisZamani,
            sure,
            kiralama.GecikmeSuresi(simdi),
            tahmini,
            kiralamaUcreti,
            kiralama.HasarBedeliToplami,
            kiralama.ToplamUcret ?? kiralamaUcreti,
            kiralama.Durum == KiralamaDurumu.Rezerve ? kiralama.AlinacakDepozito : kiralama.DepozitoTutari,
            kiralama.DepozitoMahsupTutari,
            // Depozito iadeye kadar işletmededir; entity'deki fark iadeden önce anlamlı değildir.
            tahmini ? 0m : kiralama.IadeEdilenDepozito,
            kiralama.OdenenTutar,
            kiralama.KalanBorc,
            ekipmanlar,
            detaylar.SelectMany(d => d.HasarKayitlari, (d, h) => new FisHasari(d.Ekipman.Kod, h.Aciklama, h.HasarBedeli)).ToList(),
            kiralama.Odemeler.OrderBy(o => o.OdemeTarihi).ThenBy(o => o.Id)
                .Select(o => new FisOdemesi(o.OdemeTarihi, o.OdemeTipi, o.Tutar)).ToList());
    }
}
