using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Http;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SuSporKiralama.Business.Guvenlik;
using SuSporKiralama.Business.Oneri;
using SuSporKiralama.Business.Raporlar;
using SuSporKiralama.Business.Servisler;
using SuSporKiralama.DataAccess;
using SuSporKiralama.DataAccess.Repository;
using SuSporKiralama.UI.Altyapi;
using SuSporKiralama.UI.Ekranlar;
using SuSporKiralama.UI.Formlar;
using SuSporKiralama.UI.Yerellestirme;
using SuSporKiralama.YapayZeka;

namespace SuSporKiralama.UI;

/// <summary>
/// Composition root: uygulamanın tüm nesneleri yalnızca burada birbirine bağlanır.
/// Formlar ve servisler bağımlılıklarını constructor'dan alır, kimin oluşturduğunu bilmez.
/// </summary>
internal static class Program
{
    private const string Baslik = "Su Sporları Kiralama";

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        TurkceArayuz.Uygula(); // ilk form/mesaj kutusundan önce: kültür ve DevExpress metinleri Türkçe
        HataYoneticisi.Baglan();

        // Açılıştaki hatalar (bozuk appsettings.json, hatalı DI kaydı) henüz ThreadException'a
        // gelmez; burada yakalanıp aynı şekilde işlenir.
        try
        {
            Baslat();
        }
        catch (Exception hata)
        {
            HataYoneticisi.Isle(hata);
        }
    }

    private static void Baslat()
    {
        // Tema ilk iş uygulanır; açılıştaki hata mesajları da aynı temayla görünür.
        TemaAyari.Uygula();

        var klasor = AppContext.BaseDirectory;
        if (!File.Exists(Path.Combine(klasor, "appsettings.json")))
        {
            AcilisHatasi("appsettings.json bulunamadı.\n\nsrc/SuSporKiralama.UI klasöründeki appsettings.example.json " +
                  "dosyasını appsettings.json adıyla kopyalayıp projeyi yeniden derleyin. " +
                  "Uygulama setup.exe ile kurulduysa programı yeniden kurun.");
            return;
        }

        var ayarlar = new ConfigurationBuilder()
            .SetBasePath(klasor)
            .AddJsonFile("appsettings.json")
            .Build();

        var baglantiDizesi = ayarlar.GetConnectionString("SuSporKiralama");
        if (string.IsNullOrWhiteSpace(baglantiDizesi))
        {
            AcilisHatasi("appsettings.json içinde 'ConnectionStrings:SuSporKiralama' tanımlı değil.");
            return;
        }

        // Gizli değerler ilk iş bildirilir; bundan sonraki hiçbir hata kaydına giremezler.
        HataYoneticisi.Gizle(baglantiDizesi);
        SqlConnectionStringBuilder baglanti;
        try
        {
            baglanti = new SqlConnectionStringBuilder(baglantiDizesi);
        }
        catch (Exception hata) when (hata is ArgumentException or FormatException)
        {
            AcilisHatasi("appsettings.json içindeki bağlantı dizesi geçersiz.\n\nappsettings.example.json dosyasındaki örnekle karşılaştırın.");
            return;
        }
        HataYoneticisi.Gizle(baglanti.ConnectionString); // aynı dizenin normalleştirilmiş yazımı
        HataYoneticisi.Gizle(baglanti.Password);
        var claudeAyarlari = ClaudeAyarlari.Yukle(klasor);
        HataYoneticisi.Gizle(claudeAyarlari.ApiAnahtari);

        // ValidateOnBuild: eksik/hatalı kayıt uygulama açılırken yakalanır, ilgili ekran açılınca değil.
        // ValidateScopes: singleton bir nesnenin scoped bir nesneyi (ör. DbContext) tutması engellenir.
        using var servisler = ServisleriKaydet(ayarlar, baglanti, claudeAyarlari)
            .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        if (!VeritabaniHazirla(servisler))
            return;

        var formAcici = servisler.GetRequiredService<FormAcici>();

        // Giriş → ana form döngüsü. "Çıkış Yap" ile kapanan ana formdan sonra giriş formu yeniden açılır;
        // ana form X ile kapatılırsa ya da giriş vazgeçilirse uygulama kapanır.
        while (true)
        {
            // Giriş formu her seferinde yeni oluşturulur: alanlar boş gelir, kendi kapsamı olur.
            using (var girisFormu = formAcici.Olustur<GirisFormu>())
            {
                if (girisFormu.ShowDialog() != DialogResult.OK)
                    return;
            }

            using var anaForm = formAcici.Olustur<AnaForm>();
            Application.Run(anaForm);
            if (!anaForm.CikisYapildi)
                return;
        }
    }

    private static ServiceCollection ServisleriKaydet(IConfiguration ayarlar,
        SqlConnectionStringBuilder baglanti, ClaudeAyarlari claudeAyarlari)
    {
        var servisler = new ServiceCollection();

        // --- Uygulama boyunca tek (singleton) ---
        // Oturum tek nesnedir; GirisServisi somut Oturum'u (Ac/Kapat), diğerleri IOturum'u alır.
        servisler.AddSingleton<Oturum>();
        servisler.AddSingleton<IOturum>(sp => sp.GetRequiredService<Oturum>());
        servisler.AddSingleton<IYetkiServisi, YetkiServisi>();
        servisler.AddSingleton<GirisDenemeSayaci>();
        servisler.AddSingleton(TimeProvider.System);
        servisler.AddSingleton(IsletmeAyarlariniOku(ayarlar));
        servisler.AddSingleton<FormAcici>();

        // Yapay zeka: Claude denenir, olmazsa kural tabanlı öneriye geçilir (Decorator).
        // Sağlayıcılar durumsuz, HttpClient uygulama boyunca tek olduğu için singleton.
        servisler.AddSingleton(claudeAyarlari);
        servisler.AddSingleton(new UygulamaBilgisi(baglanti.InitialCatalog,
            claudeAyarlari.AnahtarVar, claudeAyarlari.Model));
        servisler.AddSingleton<IAiOneriSaglayici>(sp => new YedekliOneriSaglayici(
            new ClaudeAiOneriSaglayici(new HttpClient(), claudeAyarlari),
            new KuralTabanliOneriSaglayici(),
            claudeAyarlari.ZamanAsimi,
            sp.GetRequiredService<TimeProvider>()));

        // --- Her form/ekran kapsamında (scoped): kendi DbContext'i ve ona bağlı nesneler ---
        // SQL loglama ayardan açılır; Trace çıktısı Visual Studio'nun Çıktı penceresinde görünür (Release'te de).
        var sqlLogla = bool.TryParse(ayarlar["Veritabani:SqlLogla"], out var acik) && acik;
        servisler.AddDbContext<SuSporKiralamaDbContext>(o =>
        {
            o.UseSqlServer(baglanti.ConnectionString);
            if (sqlLogla)
                o.SqlLogla(sql => Trace.WriteLine(sql, "SQL"));
        });
        servisler.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        servisler.AddScoped<IGirisServisi, GirisServisi>();
        servisler.AddScoped<IMusteriServisi, MusteriServisi>();
        servisler.AddScoped<IEkipmanServisi, EkipmanServisi>();
        servisler.AddScoped<IPersonelServisi, PersonelServisi>();
        servisler.AddScoped<IMusaitlikServisi, MusaitlikServisi>();
        servisler.AddScoped<IKiralamaServisi, KiralamaServisi>();
        servisler.AddScoped<IFisServisi, FisServisi>();
        servisler.AddScoped<IRaporServisi, RaporServisi>();
        servisler.AddScoped<IOneriServisi, OneriServisi>();

        // --- Formlar: her açılışta yeni nesne, FormAcici'nin açtığı kapsamın içinden ---
        servisler.AddTransient<GirisFormu>();
        servisler.AddTransient<AnaForm>();
        servisler.AddTransient<BaslangicEkrani>();
        servisler.AddTransient<DashboardEkrani>();
        servisler.AddTransient<EkipmanEkrani>();
        servisler.AddTransient<EkipmanFormu>();
        servisler.AddTransient<MusteriEkrani>();
        servisler.AddTransient<MusteriFormu>();
        servisler.AddTransient<KiralamaEkrani>();
        servisler.AddTransient<KiralamaFormu>();
        servisler.AddTransient<IadeFormu>();
        servisler.AddTransient<OdemeFormu>();
        servisler.AddTransient<FisOnizlemeFormu>();
        servisler.AddTransient<OneriEkrani>();
        servisler.AddTransient<PersonelEkrani>();
        servisler.AddTransient<PersonelFormu>();
        servisler.AddTransient<SifreFormu>();

        return servisler;
    }

    // Eksik alanlarda varsayılanlar (09:00–19:00, genel işletme adı) kullanılır.
    private static IsletmeAyarlari IsletmeAyarlariniOku(IConfiguration ayarlar)
    {
        var bolum = ayarlar.GetSection("IsletmeAyarlari");
        var varsayilan = IsletmeAyarlari.Varsayilan;
        return new IsletmeAyarlari(
            bolum["AcilisSaati"] is { } acilis ? TimeOnly.Parse(acilis, CultureInfo.InvariantCulture) : varsayilan.AcilisSaati,
            bolum["KapanisSaati"] is { } kapanis ? TimeOnly.Parse(kapanis, CultureInfo.InvariantCulture) : varsayilan.KapanisSaati)
        {
            Ad = bolum["Ad"] is { Length: > 0 } ad ? ad : varsayilan.Ad,
            Adres = bolum["Adres"] ?? varsayilan.Adres,
            Telefon = bolum["Telefon"] ?? varsayilan.Telefon
        };
    }

    /// <summary>
    /// Veritabanı kullanıma hazırsa true. Yoksa veya bekleyen migration varsa kullanıcıya sorar ve
    /// onaylarsa kurar; sunucuya ulaşılamıyorsa ne yapılacağını söyler.
    /// </summary>
    private static bool VeritabaniHazirla(IServiceProvider servisler)
    {
        string soru;
        try
        {
            using var scope = servisler.CreateScope();
            switch (VeritabaniKurulumu.DurumuOku(scope.ServiceProvider.GetRequiredService<SuSporKiralamaDbContext>()))
            {
                case VeritabaniDurumu.Hazir:
                    return true;
                case VeritabaniDurumu.Yok:
                    soru = "Veritabanı bulunamadı.\n\nVeritabanı oluşturulsun mu? Örnek kayıtlar da yüklenir.";
                    break;
                default:
                    soru = "Veritabanının tabloları eksik veya eski.\n\nVeritabanı güncellensin mi? Mevcut kayıtlar korunur.";
                    break;
            }
        }
        catch (Exception hata) when (VeritabaniKurulumu.SqlHatasi(hata) is not null)
        {
            HataYoneticisi.Kaydet(hata);
            AcilisHatasi("Veritabanı sunucusuna bağlanılamadı.\n\nappsettings.json'daki bağlantı dizesini ve LocalDB'nin kurulu " +
                  "olduğunu kontrol edin (komut satırında: sqllocaldb info).");
            return false;
        }

        if (XtraMessageBox.Show(soru, Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return false;

        return VeritabaniniKur(servisler);
    }

    private static bool VeritabaniniKur(IServiceProvider servisler)
    {
        // İşlem birkaç saniye sürer; bekleme penceresi kendi thread'inde çizilir, donmuş görünmez.
        SplashScreenManager.ShowDefaultWaitForm("Lütfen bekleyin", "Veritabanı hazırlanıyor...");
        Exception? sorun = null;
        try
        {
            using var scope = servisler.CreateScope();
            VeritabaniKurulumu.Uygula(scope.ServiceProvider.GetRequiredService<SuSporKiralamaDbContext>());
        }
        catch (Exception hata)
        {
            sorun = hata;
        }
        finally
        {
            SplashScreenManager.CloseDefaultWaitForm(); // mesaj kutusu bekleme penceresinin altında kalmasın
        }

        if (sorun is null)
            return true;

        HataYoneticisi.Kaydet(sorun);
        AcilisHatasi("Veritabanı hazırlanamadı.\n\nUygulamayı yeniden açıp tekrar deneyin. Ayrıntılar şu klasöre kaydedildi:\n" +
              KullaniciKlasoru.Loglar);
        return false;
    }

    private static void AcilisHatasi(string mesaj) =>
        XtraMessageBox.Show(mesaj, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
}
