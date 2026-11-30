using SuSporKiralama.DataAccess.Guvenlik;
using SuSporKiralama.Entities;
using SuSporKiralama.Entities.Soyut;

namespace SuSporKiralama.DataAccess.Seed;

/// <summary>
/// Geliştirme ve sunum için örnek veri. DbContext'teki UseSeeding üzerinden
/// "dotnet ef database update" veya Database.Migrate() sırasında çalışır.
/// İdempotenttir: veritabanında personel varsa hiçbir şey eklemez.
/// Zamanlar çalıştığı ana göre kurulur: son 30 güne yayılmış iadeler, biri gecikmiş iki aktif
/// kiralama, bugün ve yarın için birer rezervasyon. Böylece dashboard her demoda dolu görünür.
/// </summary>
public static class OrnekVeri
{
    public static void Yukle(SuSporKiralamaDbContext context)
    {
        if (context.Personeller.Any())
            return;

        // Tüm ekleme tek transaction'da: yarıda hata olursa hiçbir kayıt kalmaz,
        // böylece bir sonraki denemede yukarıdaki kontrol yanlışlıkla atlamaz.
        // (Migrate zaten bir transaction açtıysa onu kullanırız.)
        using var transaction = context.Database.CurrentTransaction is null
            ? context.Database.BeginTransaction()
            : null;

        // 1) Ana kayıtlar: personel, müşteri, ekipman
        var admin = new Personel("Sistem Yöneticisi", "admin", SifreHasher.Hashle("Admin123!"), Rol.Admin);
        var personel = new Personel("Deniz Kaya", "personel", SifreHasher.Hashle("Personel123!"), Rol.Personel);
        context.Personeller.AddRange(admin, personel);

        var ayse = new Musteri("Ayşe", "Yılmaz", "05321112233", DeneyimSeviyesi.Baslangic) { Eposta = "ayse.yilmaz@example.com" };
        var mehmet = new Musteri("Mehmet", "Demir", "05332223344", DeneyimSeviyesi.Orta);
        var elif = new Musteri("Elif", "Şahin", "05343334455", DeneyimSeviyesi.Ileri) { Eposta = "elif.sahin@example.com", Notlar = "Kano turlarını tercih ediyor." };
        var can = new Musteri("Can", "Öztürk", "05354445566", DeneyimSeviyesi.Baslangic);
        var zeynep = new Musteri("Zeynep", "Arslan", "05365556677", DeneyimSeviyesi.Orta) { Eposta = "zeynep.arslan@example.com" };
        var burak = new Musteri("Burak", "Koç", "05376667788", DeneyimSeviyesi.Ileri);
        var selin = new Musteri("Selin", "Aydın", "05387778899", DeneyimSeviyesi.Baslangic) { Notlar = "İlk kez SUP denedi, çocuğuyla geliyor." };
        var emre = new Musteri("Emre", "Çelik", "05398889900", DeneyimSeviyesi.Orta) { Eposta = "emre.celik@example.com" };
        var hakan = new Musteri("Hakan", "Yıldız", "05051234567", DeneyimSeviyesi.Ileri);
        var merve = new Musteri("Merve", "Kurt", "05462345678", DeneyimSeviyesi.Baslangic) { Eposta = "merve.kurt@example.com" };
        // Geçmişi olan müşteri silinmez, pasife alınır: bunun örneği.
        var oguz = new Musteri("Oğuz", "Polat", "05553456789", DeneyimSeviyesi.Orta) { AktifMi = false, Notlar = "Şehir dışına taşındı." };
        context.Musteriler.AddRange(ayse, mehmet, elif, can, zeynep, burak, selin, emre, hakan, merve, oguz);

        var sup = new List<SupBoard>
        {
            new("SUP-001", "Aqua Marina", "Beast", 150m, 1500m, 320, 120, SupBoardTipi.Sisme),
            new("SUP-002", "Aqua Marina", "Beast", 150m, 1500m, 320, 120, SupBoardTipi.Sisme),
            new("SUP-003", "Aqua Marina", "Magma", 175m, 1750m, 340, 140, SupBoardTipi.Sisme),
            new("SUP-004", "Red Paddle", "Ride 10'6", 200m, 2000m, 320, 110, SupBoardTipi.Sisme),
            new("SUP-005", "Red Paddle", "Voyager 12'6", 225m, 2500m, 381, 150, SupBoardTipi.Sisme),
            new("SUP-006", "Starboard", "Go 11'2", 250m, 3000m, 340, 130, SupBoardTipi.Sert),
            new("SUP-007", "Starboard", "Touring 12'6", 250m, 3000m, 381, 140, SupBoardTipi.Sert),
            new("SUP-008", "Starboard", "Go 10'8", 225m, 2500m, 325, 120, SupBoardTipi.Sert) { Durum = EkipmanDurumu.Bakimda },
        };
        var kano = new List<Kano>
        {
            new("KANO-001", "Pelican", "Argo 100X", 600m, 2500m, 1),
            new("KANO-002", "Old Town", "Discovery 169", 800m, 4000m, 2),
            new("KANO-003", "Old Town", "Guide 160", 900m, 4500m, 3),
        };
        var bedenler = new[] { Beden.S, Beden.S, Beden.M, Beden.M, Beden.M, Beden.L, Beden.L, Beden.L, Beden.XL, Beden.XL };
        var ylk = bedenler
            .Select((beden, i) => new CanYelegi($"YLK-{i + 1:000}", "Decathlon", "Itiwit 100N", 50m, 200m, beden))
            .ToList();

        context.Ekipmanlar.AddRange(sup);
        context.Ekipmanlar.AddRange(kano);
        context.Ekipmanlar.AddRange(ylk);

        context.SaveChanges(); // Id'ler oluştu; kiralamalarda kullanılabilir.

        // 2) Kiralamalar. Durumlar entity metotlarıyla (TeslimEt/Tamamla) değişir; ücret, depozito
        // mahsubu ve ekipman durumu uygulamadaki iade akışıyla aynı kurallarla hesaplanır.
        // Kronolojik sırayla kurulur: bir ekipmanın son durumu, onu kullanan son işlemden gelir.
        // Listeler sıfırdan başlar: sup[0] = SUP-001, ylk[2] = YLK-003.
        var bugun = DateTime.Today;
        var simdi = DateTime.Now;
        var saatBasi = bugun.AddHours(simdi.Hour); // ör. 14:37 → 14:00; veriler düzgün saatlerde görünür
        DateTime Gun(int gunOnce, double saat) => bugun.AddDays(-gunOnce).AddHours(saat);
        var kiralamalar = new List<Kiralama>();

        // 2a) Son 30 güne yayılmış iadeler (gelir grafikleri ve en çok kiralananlar raporu için).
        // Sıralamada SUP-001 (5 kez) ve SUP-002 (4 kez) öne çıkar; her ekipman türü kullanılır.
        kiralamalar.Add(Odenmis(Tamamlanmis(oguz, personel, Gun(29, 10), 2, null, sup[0], ylk[2]), OdemeTipi.Nakit));
        kiralamalar.Add(Odenmis(Tamamlanmis(elif, admin, Gun(27, 11), 4, null, kano[1], ylk[3], ylk[5]), OdemeTipi.KrediKarti));
        // 20 dk geç iade: SUP saatlik ücretlenir, 3 saat yazılır.
        kiralamalar.Add(Odenmis(Tamamlanmis(ayse, personel, Gun(25, 14), 2, 2 + 20 / 60.0, sup[1], ylk[0]), OdemeTipi.Nakit));
        kiralamalar.Add(Odenmis(Tamamlanmis(burak, personel, Gun(22, 9.5), 3, null, sup[5]), OdemeTipi.Havale));
        kiralamalar.Add(Odenmis(Tamamlanmis(selin, admin, Gun(20, 10), 2, null, sup[0], ylk[1]), OdemeTipi.Nakit));

        // Bir kiralamanın birden fazla ödemesi olabilir (1-N): önce nakit, kalanı kartla.
        var aileTuru = Tamamlanmis(emre, personel, Gun(18, 13), 8, null, kano[2], ylk[6], ylk[7], ylk[8]);
        Ode(aileTuru, 500m, OdemeTipi.Nakit, aileTuru.GercekBitisZamani!.Value, "Nakit kısmı");
        Ode(aileTuru, aileTuru.KalanBorc, OdemeTipi.KrediKarti, aileTuru.GercekBitisZamani!.Value, "Kalan tutar");
        kiralamalar.Add(aileTuru);

        kiralamalar.Add(Odenmis(Tamamlanmis(mehmet, personel, Gun(16, 10), 2, null, sup[1], ylk[4]), OdemeTipi.KrediKarti));
        kiralamalar.Add(Odenmis(Tamamlanmis(can, personel, Gun(14, 15), 1, null, sup[0], ylk[2]), OdemeTipi.Nakit));
        kiralamalar.Add(Odenmis(Tamamlanmis(hakan, admin, Gun(12, 10), 4, null, kano[0], ylk[9]), OdemeTipi.Havale));
        kiralamalar.Add(Odenmis(Tamamlanmis(zeynep, personel, Gun(10, 11), 2, null, sup[4], ylk[5]), OdemeTipi.KrediKarti));
        kiralamalar.Add(Odenmis(Tamamlanmis(elif, personel, Gun(8, 9), 3, null, sup[0], sup[1], ylk[3], ylk[4]), OdemeTipi.Nakit));
        kiralamalar.Add(Odenmis(Tamamlanmis(merve, admin, Gun(6, 14), 4, null, kano[1], ylk[0], ylk[1]), OdemeTipi.KrediKarti));
        kiralamalar.Add(Odenmis(Tamamlanmis(selin, personel, Gun(4, 10), 2, null, sup[4], ylk[7]), OdemeTipi.Nakit));

        // Hasarlı iade: 300 TL hasar 1750 TL depozitodan düşülür (kısmen iade), SUP-003 Bakımda'ya alınır.
        // Hasar kaydı Tamamla'dan önce eklenmeli; mahsup ve ekipman durumu Tamamla içinde hesaplanır.
        var hasarli = TeslimEdilmis(mehmet, personel, Gun(2, 14), TimeSpan.FromHours(2), sup[2]);
        var hasarAni = hasarli.BaslangicZamani.AddMinutes(90);
        hasarli.Detaylar.First().HasarKayitlari.Add(new HasarKaydi(0, "Kanat (fin) yuvasında çatlak.", 300m) { KayitTarihi = hasarAni });
        hasarli.Tamamla(hasarAni);
        kiralamalar.Add(Odenmis(hasarli, OdemeTipi.Havale, aciklama: "Hasar bedeli depozitodan düşüldü"));

        kiralamalar.Add(Odenmis(Tamamlanmis(burak, admin, Gun(1, 10), 2, null, sup[0], ylk[8]), OdemeTipi.KrediKarti));

        // Borcu kapanmamış iade: 1000 TL'nin 500 TL'si ödendi (8. aşamadaki ödeme alma için örnek).
        var borclu = Tamamlanmis(ayse, personel, Gun(1, 15), 4, null, kano[2], ylk[6], ylk[2]);
        Ode(borclu, 500m, OdemeTipi.Nakit, borclu.GercekBitisZamani!.Value, "Kalanı sonra ödenecek");
        kiralamalar.Add(borclu);

        // Bugün iade edilip ödemesi şimdi alınan kiralama: "bugünkü gelir" seed hangi saatte
        // çalışırsa çalışsın bugüne düşer (iade gece yarısından önceye denk gelse bile).
        var bugunkuIade = Tamamlanmis(emre, personel, saatBasi.AddHours(-3), 2, null, sup[1], ylk[9]);
        kiralamalar.Add(Odenmis(bugunkuIade, OdemeTipi.Nakit, simdi));

        // 2b) Süren kiralamalar: biri planlanan bitişi 2 saat önce geçmiş (gecikmiş), biri normal.
        kiralamalar.Add(TeslimEdilmis(zeynep, personel, saatBasi.AddHours(-5), TimeSpan.FromHours(3), sup[3], ylk[5]));
        kiralamalar.Add(TeslimEdilmis(hakan, admin, saatBasi.AddHours(-1), TimeSpan.FromHours(3), sup[6], ylk[1]));

        // 2c) Rezervasyonlar: bugün (bir saat sonra; gece 23'ten sonra çalışırsa bu saatin başı,
        // yine bugün içinde kalır) ve yarın sabah.
        var bugunRezervasyon = saatBasi.AddHours(1) < bugun.AddDays(1) ? saatBasi.AddHours(1) : saatBasi;
        kiralamalar.Add(Rezervasyon(merve, personel, bugunRezervasyon, simdi, sup[5], ylk[4]));
        kiralamalar.Add(Rezervasyon(can, admin, bugun.AddDays(1).AddHours(10), simdi, kano[2], ylk[6], ylk[7]));

        // 3) Kalıcı arızalı kano kullanım dışı bırakıldı (geçmişi olduğu için silinmez).
        kano[0].Durum = EkipmanDurumu.HizmetDisi;

        // Ödemeler kiralamaların Odemeler koleksiyonunda; EF kiralama Id'sini kayıtta kendisi bağlar.
        context.Kiralamalar.AddRange(kiralamalar);
        context.SaveChanges();
        transaction?.Commit();
    }

    private static Kiralama KiralamaOlustur(Musteri musteri, Personel personel, DateTime baslangic,
        TimeSpan planlananSure, params Ekipman[] ekipmanlar)
    {
        var kiralama = new Kiralama(musteri.Id, personel.Id, baslangic, baslangic + planlananSure)
        {
            OlusturmaTarihi = baslangic
        };
        foreach (var ekipman in ekipmanlar)
            kiralama.Detaylar.Add(new KiralamaDetay(ekipman)); // fiyat kopyalanır
        return kiralama;
    }

    // Başlangıç anında teslim edilmiş (Aktif) kiralama: depozito alınır, ekipmanlar Kirada olur.
    private static Kiralama TeslimEdilmis(Musteri musteri, Personel personel, DateTime baslangic,
        TimeSpan planlananSure, params Ekipman[] ekipmanlar)
    {
        var kiralama = KiralamaOlustur(musteri, personel, baslangic, planlananSure, ekipmanlar);
        kiralama.TeslimEt(baslangic);
        return kiralama;
    }

    // Teslim edilip iadesi alınmış kiralama; iadeSaat verilmezse planlanan bitişte iade edilir.
    private static Kiralama Tamamlanmis(Musteri musteri, Personel personel, DateTime baslangic,
        double planlananSaat, double? iadeSaat, params Ekipman[] ekipmanlar)
    {
        var kiralama = TeslimEdilmis(musteri, personel, baslangic, TimeSpan.FromHours(planlananSaat), ekipmanlar);
        kiralama.Tamamla(baslangic.AddHours(iadeSaat ?? planlananSaat));
        return kiralama;
    }

    // Kalan borcun tamamı tek ödemeyle alınır (tarih verilmezse iade anı).
    private static Kiralama Odenmis(Kiralama kiralama, OdemeTipi tip, DateTime? tarih = null, string? aciklama = null)
    {
        Ode(kiralama, kiralama.KalanBorc, tip, tarih ?? kiralama.GercekBitisZamani!.Value, aciklama);
        return kiralama;
    }

    // KiralamaId 0 verilir; ödeme kiralamayla birlikte kaydedilince EF doldurur.
    private static void Ode(Kiralama kiralama, decimal tutar, OdemeTipi tip, DateTime tarih, string? aciklama) =>
        kiralama.Odemeler.Add(new Odeme(0, tutar, tip, tarih) { Aciklama = aciklama, OlusturmaTarihi = tarih });

    private static Kiralama Rezervasyon(Musteri musteri, Personel personel, DateTime baslangic,
        DateTime olusturma, params Ekipman[] ekipmanlar)
    {
        var kiralama = KiralamaOlustur(musteri, personel, baslangic, TimeSpan.FromHours(2), ekipmanlar);
        kiralama.OlusturmaTarihi = olusturma;
        return kiralama;
    }
}
