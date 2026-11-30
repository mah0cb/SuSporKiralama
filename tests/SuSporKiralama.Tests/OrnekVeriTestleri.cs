using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using SuSporKiralama.Business.Raporlar;
using SuSporKiralama.DataAccess.Seed;
using SuSporKiralama.Entities;
using SuSporKiralama.Entities.Soyut;

namespace SuSporKiralama.Tests;

/// <summary>
/// Örnek verinin iş kurallarıyla tutarlı olduğunu doğrular. Seed çalıştığı ana göre veri
/// ürettiği için testler de gerçek saatle (DateTime.Now / TimeProvider.System) çalışır.
/// </summary>
public class OrnekVeriTestleri : IDisposable
{
    private readonly TestVeritabani _db = new();
    private readonly List<Kiralama> _kiralamalar;

    public OrnekVeriTestleri()
    {
        OrnekVeri.Yukle(_db.Context);
        _kiralamalar = _db.Context.Kiralamalar
            .Include(k => k.Odemeler)
            .Include(k => k.Detaylar).ThenInclude(d => d.Ekipman)
            .Include(k => k.Detaylar).ThenInclude(d => d.HasarKayitlari)
            .ToList();
    }

    public void Dispose() => _db.Dispose();

    private List<Kiralama> Durumda(KiralamaDurumu durum) => _kiralamalar.Where(k => k.Durum == durum).ToList();

    private RaporServisi RaporServisi() =>
        new(_db.Repo<Odeme>(), _db.Repo<Kiralama>(), _db.Repo<KiralamaDetay>(), _db.Repo<Ekipman>(),
            TestOturumu.AdminOlarakGiris().Yetki(), TimeProvider.System, IsletmeAyarlari.Varsayilan);

    [Fact]
    public void Idempotent_IkinciCagriHicbirSeyEklemez()
    {
        OrnekVeri.Yukle(_db.Context);

        Assert.Equal(2, _db.Context.Personeller.Count());
        Assert.Equal(11, _db.Context.Musteriler.Count());
        Assert.Equal(21, _db.Context.Ekipmanlar.Count());
        Assert.Equal(21, _db.Context.Kiralamalar.Count());
    }

    [Fact]
    public void Personel_GelistirmeKullanicilariAynenKalir()
    {
        var personeller = _db.Context.Personeller.ToList();
        Assert.Equal(Rol.Admin, Assert.Single(personeller, p => p.KullaniciAdi == "admin").Rol);
        Assert.Equal(Rol.Personel, Assert.Single(personeller, p => p.KullaniciAdi == "personel").Rol);
    }

    [Fact]
    public void Musteriler_GecerliTelefonFarkliDeneyimVePasifMusteri()
    {
        var musteriler = _db.Context.Musteriler.ToList();

        // MusteriServisi'nin normalize ettiği biçim.
        Assert.All(musteriler, m => Assert.Matches(new Regex("^05[0-9]{9}$"), m.Telefon));
        Assert.Equal(musteriler.Count, musteriler.Select(m => m.Telefon).Distinct().Count());
        Assert.Equal(3, musteriler.Select(m => m.DeneyimSeviyesi).Distinct().Count());

        var pasif = Assert.Single(musteriler, m => !m.AktifMi);
        Assert.Contains(_kiralamalar, k => k.MusteriId == pasif.Id); // pasife alınma sebebi: geçmişi var
    }

    [Fact]
    public void Kiralamalar_BeklenenDurumlardaVeZamanlarda()
    {
        var simdi = DateTime.Now;
        var bugun = DateTime.Today;

        Assert.Equal(17, Durumda(KiralamaDurumu.Tamamlandi).Count);

        var aktifler = Durumda(KiralamaDurumu.Aktif);
        Assert.Equal(2, aktifler.Count);
        Assert.Single(aktifler, k => k.PlanlananBitisZamani < simdi);   // gecikmiş
        Assert.Single(aktifler, k => k.PlanlananBitisZamani > simdi);   // normal

        var rezervasyonlar = Durumda(KiralamaDurumu.Rezerve);
        Assert.Single(rezervasyonlar, k => k.BaslangicZamani.Date == bugun);
        Assert.Single(rezervasyonlar, k => k.BaslangicZamani.Date == bugun.AddDays(1));
    }

    [Fact]
    public void Borclar_OdemelerUcretiAsmazYalnizcaBirKiralamadaBorcVar()
    {
        var tamamlananlar = Durumda(KiralamaDurumu.Tamamlandi);
        Assert.All(_kiralamalar, k => Assert.True(k.KalanBorc >= 0));

        var borclu = Assert.Single(tamamlananlar, k => k.KalanBorc > 0);
        Assert.Equal(500m, borclu.KalanBorc);

        // Teslim edilmemiş veya iadesi alınmamış kiralamaya ödeme alınmaz.
        Assert.All(_kiralamalar.Where(k => k.Durum != KiralamaDurumu.Tamamlandi), k => Assert.Empty(k.Odemeler));
    }

    [Fact]
    public void Depozitolar_DurumaGoreTutarli()
    {
        Assert.All(Durumda(KiralamaDurumu.Aktif), k =>
        {
            Assert.Equal(DepozitoDurumu.Alindi, k.DepozitoDurumu);
            Assert.Equal(k.Detaylar.Sum(d => d.Ekipman.DepozitoTutari), k.DepozitoTutari);
        });
        Assert.All(Durumda(KiralamaDurumu.Rezerve), k => Assert.Equal(DepozitoDurumu.Alinmadi, k.DepozitoDurumu));

        var tamamlananlar = Durumda(KiralamaDurumu.Tamamlandi);
        var hasarli = Assert.Single(tamamlananlar, k => k.HasarBedeliToplami > 0);
        Assert.Equal(DepozitoDurumu.KismenIadeEdildi, hasarli.DepozitoDurumu);
        Assert.Equal(300m, hasarli.DepozitoMahsupTutari);
        Assert.All(tamamlananlar.Where(k => k != hasarli), k => Assert.Equal(DepozitoDurumu.IadeEdildi, k.DepozitoDurumu));
    }

    [Fact]
    public void Ekipmanlar_DurumlarKiralamalarlaTutarli()
    {
        var ekipmanlar = _db.Context.Ekipmanlar.ToList();

        // Kirada olanlar tam olarak aktif kiralamalardaki ekipmanlardır.
        var aktifEkipmanlar = Durumda(KiralamaDurumu.Aktif).SelectMany(k => k.Detaylar).Select(d => d.EkipmanId).Order();
        Assert.Equal(aktifEkipmanlar, ekipmanlar.Where(e => e.Durum == EkipmanDurumu.Kirada).Select(e => e.Id).Order());

        // Hasarlı iade edilen ekipman bakımda.
        var hasarliEkipman = _kiralamalar.SelectMany(k => k.Detaylar).Single(d => d.HasarKayitlari.Count > 0).Ekipman;
        Assert.Equal(EkipmanDurumu.Bakimda, hasarliEkipman.Durum);

        Assert.Equal(2, ekipmanlar.Count(e => e.Durum == EkipmanDurumu.Bakimda));
        Assert.Single(ekipmanlar, e => e.Durum == EkipmanDurumu.HizmetDisi);
    }

    [Fact]
    public void Ekipmanlar_AyniEkipmaninKiralamalariCakismaz()
    {
        var simdi = DateTime.Now;
        var araliklar = _kiralamalar
            .SelectMany(k => k.Detaylar.Select(d => (d.EkipmanId,
                Baslangic: k.BaslangicZamani,
                // İade edilmemiş gecikmiş kiralama şimdiye kadar dolu sayılır (MusaitlikServisi ile aynı).
                Bitis: k.GercekBitisZamani ?? (k.PlanlananBitisZamani > simdi ? k.PlanlananBitisZamani : simdi))))
            .GroupBy(a => a.EkipmanId);

        foreach (var grup in araliklar)
        {
            var sirali = grup.OrderBy(a => a.Baslangic).ToList();
            for (var i = 1; i < sirali.Count; i++)
                Assert.True(sirali[i].Baslangic >= sirali[i - 1].Bitis, $"Ekipman {grup.Key} için kiralamalar çakışıyor.");
        }
    }

    [Fact]
    public void Dashboard_OzetDegerleriDolu()
    {
        var ozet = RaporServisi().DashboardOzeti();

        Assert.Equal(350m, ozet.BugunkuGelir); // SUP-002 2 saat (300) + yelek (50)
        Assert.Equal(2, ozet.AktifKiralamaSayisi);
        Assert.Equal(1, ozet.GecikmisKiralamaSayisi);
        Assert.Equal(1, ozet.BugunkuRezervasyonSayisi);
        Assert.Equal(2, ozet.BakimdakiEkipmanSayisi);
        Assert.Equal(14, ozet.MusaitEkipmanSayisi);
    }

    [Fact]
    public void Raporlar_GelirFarkliGunlereYayilirVeSiralamaBelirgin()
    {
        var servis = RaporServisi();
        var bugun = DateOnly.FromDateTime(DateTime.Today);

        Assert.True(servis.GunlukGelirler(bugun.AddDays(-29), bugun).Count(g => g.Tutar > 0) >= 10);

        var enCok = servis.EnCokKiralananlar(DateTime.Today.AddDays(-30), DateTime.Today.AddDays(1), 3);
        Assert.Equal(("SUP-001", 5), (enCok[0].Kod, enCok[0].KiralanmaSayisi));
        Assert.Equal(("SUP-002", 4), (enCok[1].Kod, enCok[1].KiralanmaSayisi));

        var kiralananTurler = _kiralamalar.SelectMany(k => k.Detaylar).Select(d => d.Ekipman.GetType()).Distinct();
        Assert.Equal(3, kiralananTurler.Count());
    }
}
