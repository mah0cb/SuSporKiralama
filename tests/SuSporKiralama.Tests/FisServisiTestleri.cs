using Microsoft.Extensions.Time.Testing;
using SuSporKiralama.Business.Guvenlik;
using SuSporKiralama.Business.Istisnalar;
using SuSporKiralama.Business.Raporlar;
using SuSporKiralama.Business.Servisler;
using SuSporKiralama.Entities;

namespace SuSporKiralama.Tests;

public class FisServisiTestleri : IDisposable
{
    // "Şimdi" 1 Temmuz 12:00. SUP: 150 TL/saat, 1500 TL depozito; yelek: 50 TL sabit, 200 TL depozito.
    private static readonly DateTime Bugun = new(2026, 7, 1);
    private static DateTime Saat(double saat) => Bugun.AddHours(saat);

    private static readonly IsletmeAyarlari Isletme = IsletmeAyarlari.Varsayilan with
    {
        Ad = "Test Su Sporları", Adres = "Test Sahili 1", Telefon = "0500 111 22 33"
    };

    private readonly TestVeritabani _db = new();
    private readonly FakeTimeProvider _zaman = new(new DateTimeOffset(Saat(12), TimeSpan.Zero));
    private readonly Musteri _musteri;
    private readonly Personel _personel;
    private readonly SupBoard _sup;
    private readonly CanYelegi _yelek;

    public FisServisiTestleri()
    {
        _musteri = _db.MusteriEkle();
        _personel = _db.PersonelEkle();
        _sup = _db.SupEkle();
        _yelek = _db.YelekEkle();
    }

    public void Dispose() => _db.Dispose();

    private FisServisi Servis(Oturum oturum) => new(_db.Repo<Kiralama>(), Isletme, oturum.Yetki(), _zaman);

    private KiralamaFisi Fis(Kiralama kiralama) => Servis(TestOturumu.PersonelOlarakGiris(_personel)).FisGetir(kiralama.Id);

    private Kiralama Kur(double baslangic, double bitis, KiralamaDurumu durum) =>
        _db.KiralamaKur(_musteri, _personel, Saat(baslangic), Saat(bitis), durum, _sup, _yelek);

    // İade: hasar kaydı entity akışındaki gibi Tamamla'dan önce eklenir.
    private Kiralama IadeKur(double iadeSaati, decimal hasar = 0)
    {
        var kiralama = Kur(8, 10, KiralamaDurumu.Aktif);
        if (hasar > 0)
            kiralama.Detaylar.First().HasarKayitlari.Add(new HasarKaydi(0, "Fin kırık", hasar));
        kiralama.Tamamla(Saat(iadeSaati));
        _db.Context.SaveChanges();
        return kiralama;
    }

    [Fact]
    public void Rezervasyon_TahminiUcretVeAlinacakDepozito()
    {
        var fis = Fis(Kur(14, 16, KiralamaDurumu.Rezerve));

        Assert.Equal(KiralamaDurumu.Rezerve, fis.Durum);
        Assert.True(fis.UcretTahmini);
        Assert.Equal(TimeSpan.FromHours(2), fis.Sure);
        Assert.Null(fis.GercekBitis);
        Assert.Equal([300m, 50m], fis.Ekipmanlar.Select(e => e.Ucret)); // 2 saat × 150, sabit 50
        Assert.Equal(350m, fis.ToplamUcret);
        Assert.Equal(1700m, fis.Depozito);
        Assert.Equal(0m, fis.IadeEdilenDepozito);
        Assert.Equal(0m, fis.KalanBorc); // tahmin borç sayılmaz
    }

    [Fact]
    public void Aktif_FiyatVeDepozitoSonradanDegisseDeTeslimAnindakiTutarlar()
    {
        var kiralama = Kur(11, 14, KiralamaDurumu.Aktif);
        _sup.BirimUcret = 999m;
        _sup.DepozitoTutari = 9999m;
        _db.Context.SaveChanges();

        var fis = Fis(kiralama);

        Assert.True(fis.UcretTahmini);
        Assert.Equal(150m, fis.Ekipmanlar[0].BirimUcret);
        Assert.Equal(500m, fis.ToplamUcret); // 3 saat × 150 + 50
        Assert.Equal(1700m, fis.Depozito);
        Assert.Equal(0m, fis.IadeEdilenDepozito); // depozito hâlâ işletmede
        Assert.Equal(TimeSpan.Zero, fis.Gecikme);
    }

    [Fact]
    public void GecikmisAktif_GecikmeSimdiyeGore_TahminPlanlananSureyle()
    {
        var fis = Fis(Kur(8, 10, KiralamaDurumu.Aktif));

        Assert.Equal(TimeSpan.FromHours(2), fis.Gecikme);
        Assert.Equal(350m, fis.ToplamUcret);
    }

    [Fact]
    public void Iade_GercekSureKesinUcretVeGecikme()
    {
        var fis = Fis(IadeKur(iadeSaati: 10.5));

        Assert.False(fis.UcretTahmini);
        Assert.Equal(Saat(10.5), fis.GercekBitis);
        Assert.Equal(TimeSpan.FromMinutes(150), fis.Sure);
        Assert.Equal(TimeSpan.FromMinutes(30), fis.Gecikme);
        Assert.Equal(500m, fis.KiralamaUcreti); // 2,5 saat → 3 × 150 + 50
        Assert.Equal(500m, fis.ToplamUcret);
        Assert.Equal(1700m, fis.IadeEdilenDepozito);
        Assert.Equal(500m, fis.KalanBorc);
        Assert.Empty(fis.Hasarlar);
        Assert.Empty(fis.Odemeler);
    }

    [Fact]
    public void Iade_HasarDepozitoyuAsinca_MahsupVeKalanBorc()
    {
        var fis = Fis(IadeKur(iadeSaati: 10, hasar: 2000m));

        Assert.Equal(new FisHasari("SUP-001", "Fin kırık", 2000m), Assert.Single(fis.Hasarlar));
        Assert.Equal(350m, fis.KiralamaUcreti);
        Assert.Equal(2000m, fis.HasarToplami);
        Assert.Equal(2350m, fis.ToplamUcret);
        Assert.Equal(1700m, fis.DepozitoMahsubu);
        Assert.Equal(0m, fis.IadeEdilenDepozito);
        Assert.Equal(650m, fis.KalanBorc); // 350 ücret + depozitoyu aşan 300
    }

    [Fact]
    public void Iade_OdemelerTariheGoreSirali_OdenenVeKalan()
    {
        var kiralama = IadeKur(iadeSaati: 10);
        kiralama.Odemeler.Add(new Odeme(0, 200m, OdemeTipi.KrediKarti, Saat(11)));
        kiralama.Odemeler.Add(new Odeme(0, 100m, OdemeTipi.Nakit, Saat(10)));
        _db.Context.SaveChanges();

        var fis = Fis(kiralama);

        Assert.Equal([new(Saat(10), OdemeTipi.Nakit, 100m), new(Saat(11), OdemeTipi.KrediKarti, 200m)], fis.Odemeler);
        Assert.Equal(300m, fis.OdenenToplam);
        Assert.Equal(50m, fis.KalanBorc);
    }

    [Fact]
    public void BaslikBilgileri_AyarlardanVeKayittan()
    {
        var kiralama = Kur(14, 16, KiralamaDurumu.Rezerve);

        var fis = Fis(kiralama);

        Assert.Equal(("Test Su Sporları", "Test Sahili 1", "0500 111 22 33"), (fis.IsletmeAdi, fis.IsletmeAdresi, fis.IsletmeTelefonu));
        Assert.Equal((kiralama.Id, Saat(12)), (fis.FisNo, fis.DuzenlenmeZamani));
        Assert.Equal(("Test Müşteri", "05320000000", "Test Personel"), (fis.Musteri, fis.MusteriTelefonu, fis.Personel));
        Assert.Equal(("SUP-001", nameof(SupBoard), "Aqua Marina Beast"),
            (fis.Ekipmanlar[0].Kod, fis.Ekipmanlar[0].Tur, fis.Ekipmanlar[0].MarkaModel));
    }

    [Fact]
    public void FisGetir_HicbirSeyiDegistirmez()
    {
        var kiralama = Kur(14, 16, KiralamaDurumu.Rezerve);
        _db.Context.ChangeTracker.Clear();

        Fis(kiralama);

        Assert.Empty(_db.Context.ChangeTracker.Entries()); // takip edilen nesne yok, kaydedilecek şey de yok
    }

    [Fact]
    public void IptalEdilmis_FisYok()
    {
        var kiralama = Kur(14, 16, KiralamaDurumu.IptalEdildi);
        Assert.Throws<IslemYapilamazException>(() => Fis(kiralama));
    }

    [Fact]
    public void OlmayanKiralama_Hata() =>
        Assert.Throws<KayitBulunamadiException>(() => Servis(TestOturumu.PersonelOlarakGiris(_personel)).FisGetir(999));

    [Fact]
    public void OturumYoksa_Yetkisiz()
    {
        var kiralama = Kur(14, 16, KiralamaDurumu.Rezerve);
        Assert.Throws<YetkisizIslemException>(() => Servis(new Oturum()).FisGetir(kiralama.Id));
    }
}
