# SuSporKiralama

Su sporları ekipmanı (SUP board, kano, can yeleği) kiralayan bir işletme için masaüstü otomasyonu. Nesne Tabanlı Programlama dersi dönem projesi olarak katmanlı mimaride C# ile geliştirildi.

**Özellikler**

- **Kiralama akışı:** kapıdan kiralama, rezervasyon, teslim, iade, ödeme ve iptal; zaman aralığına göre müsaitlik kontrolü
- **Türe göre ücret:** SUP saatlik, kano 4 saatlik blok, can yeleği sabit ücretlidir; kiralama anındaki fiyat korunur
- **Depozito ve hasar:** hasar bedeli önce depozitodan kesilir, kalanı borç olur; kaydetmeden önce önizleme gösterilir
- **Kayıt ekranları:** ekipman, müşteri ve personel; arama, filtre ve Excel'e aktarma
- **Dashboard:** günlük ve aylık gelir, en çok kiralananlar, doluluk; PNG ve PDF çıktısı
- **Kiralama fişi:** rezervasyon, teslim ve iade belgeleri; yazdırma ve PDF
- **Yapay zeka ile ekipman önerisi:** Claude API; kullanılamazsa kural tabanlı yedek
- **Yetki:** Yönetici ve Personel rolleri, özetlenmiş şifreler, hatalı girişte geçici kilit

**İçindekiler:** [Proje raporu](#proje-raporu) · [Ekran görüntüleri](#ekran-görüntüleri) · [Teknolojiler](#kullanılan-teknolojiler) · [Hazır kurulum paketi](#hazır-kurulum-paketi) · [Kaynaktan kurulum](#kurulum) · [Çalıştırma](#uygulamayı-çalıştırma) · [Ayarlar](#ayarlar) · [Demo öncesi](#demo-öncesi) · [Fiş](#kiralama-fişi) · [Yapay zeka özelliği](#yapay-zeka-özelliği) · [Mimari](#mimari) · [Testler](#testler) · [Geliştirme süreci](#geliştirme-süreci) · [Yapay zeka araçları](#yapay-zeka-araçlarının-kullanımı) · [Sınırlamalar](#bilinen-sınırlamalar) · [Gelecek](#gelecek-geliştirmeler)

## Proje raporu

[Final proje raporu (PDF)](docs/SuSporKiralama_Proje_Raporu.pdf)

## Ekran görüntüleri

**Giriş.** Art arda 5 hatalı denemede kullanıcı adı 5 dakika kilitlenir.

![Giriş formu](docs/ekran-goruntuleri/a10-01-giris-formu.png)

**Dashboard.** Özet kutucuklar ve grafikler; kutucuğa tıklanınca ilgili liste açılır. Yalnızca yönetici görür.

![Dashboard](docs/ekran-goruntuleri/a8b-01-dashboard.png)

**Ekipmanlar.** Tür ve duruma göre filtrelenen liste.

![Ekipman ekranı](docs/ekran-goruntuleri/a7-01-ekipman-ekrani.png)

**Kiralamalar.** Gecikmiş kiralama kırmızıdır; butonlar seçili kiralamanın durumuna göre açılır.

![Kiralama listesi](docs/ekran-goruntuleri/a10-02-kiralama-listesi.png)

**İade.** Hasar işaretlenince ödenecek tutar ve iade edilecek depozito hemen yenilenir.

![İade formu](docs/ekran-goruntuleri/a10-03-iade-formu.png)

**İade fişi.** Yazdırılabilir veya PDF olarak kaydedilebilir.

![İade fişi](docs/ekran-goruntuleri/a9-02-iade-fisi.png)

**Ekipman önerisi.** Serbest metinle yazılan ihtiyaca Claude'un verdiği gerçek bir öneri.

![Claude önerisi](docs/ekran-goruntuleri/a9-06c-claude-onerisi.png)

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / platform | C#, .NET 10 |
| Veri erişimi | Entity Framework Core 10 (Code First, Fluent API, migration) |
| Veritabanı | SQL Server LocalDB |
| Arayüz | Windows Forms + DevExpress 26.1 (RibbonForm, XtraForm, DocumentManager, WXI teması) |
| Bağımlılıkların bağlanması | Microsoft.Extensions.DependencyInjection (composition root: `Program.cs`) |
| Yapay zeka | Claude API (Messages API, HttpClient) ile ekipman önerisi; internet yoksa kural tabanlı yedek |
| Raporlama | DevExpress XtraReports (fiş), XtraCharts (dashboard) |
| Test | xUnit, bellekte SQLite |

## Hazır kurulum paketi

Uygulamayı yalnızca kullanmak için kaynak koda, .NET'e veya DevExpress'e gerek yoktur; hepsi paketin içindedir.

1. **İndirin:** [Releases](https://github.com/mah0cb/SuSporKiralama/releases) sayfasından `SuSporKiralama-Setup-1.1.0.exe` (64 bit Windows 10/11).
2. **LocalDB:** Uygulama verilerini SQL Server LocalDB'de saklar ve LocalDB pakette yoktur. Kurulum LocalDB'yi bulamazsa uyarır ve [Microsoft'un LocalDB sayfasını](https://learn.microsoft.com/tr-tr/sql/database-engine/configure-windows/sql-server-express-localdb) açmayı önerir. Kuruluma devam edebilirsiniz, ancak uygulamayı açmadan önce LocalDB'yi yükleyin.
3. **Kurun:** Sihirbazı izleyin. Dosya imzalı olmadığı için Windows SmartScreen uyarı verebilir: **Ek bilgi → Yine de çalıştır**.
4. **İlk açılış:** Uygulama "Veritabanı oluşturulsun mu?" diye sorar. **Evet** denince veritabanını kurar ve o ana göre hazırlanmış örnek veriyi yükler.
5. **Giriş yapın:** [Örnek kullanıcılar](#uygulamayı-çalıştırma).

**Yapay zeka (isteğe bağlı):** Pakette API anahtarı yoktur. Claude önerisi için `ANTHROPIC_API_KEY` ortam değişkenini tanımlayıp uygulamayı yeniden açın ([Yapay zeka anahtarı](#yapay-zeka-anahtarı)). Anahtar yoksa öneriler kural tabanlı gelir.

- Ayarlar kurulum klasöründeki `appsettings.json` dosyasındadır; değiştirmek için düzenleyiciyi yönetici olarak açın. Yeniden kurulum bu dosyayı ezmez.
- Kaldırma (Ayarlar → Uygulamalar) veritabanını, logları ve tema ayarını silmez.

### Paketi derleme

[Inno Setup 6](https://jrsoftware.org/isdl.php) ve [kaynaktan kurulum gereksinimleri](#gereksinimler) gerekir:

```powershell
.\scripts\setup-olustur.ps1
```

Betik uygulamayı `publish/` klasörüne yayınlar, `installer/SuSporKiralama.iss` ile paketler ve `installer/Output/` altındaki setup dosyasının yolunu yazar. İki klasör de gitignore'dadır. Yerel `appsettings.json` pakete girmez; yerine `appsettings.example.json` konur. Sürüm numarası `SuSporKiralama.UI.csproj` içindeki `Version` alanından gelir.

## Kurulum

Kaynak koddan derlemek içindir.

### Gereksinimler

- .NET 10 SDK
- SQL Server Express LocalDB (Visual Studio Installer → Tek tek bileşenler → "SQL Server Express LocalDB")
- **DevExpress 26.1** (WinForms bileşenleri) kurulu olmalı: arayüz projesi DevExpress paketlerini kurulumla gelen yerel NuGet kaynağından ("DevExpress 26.1 Local") alır. Lisans anahtarı kullanıcının kendi klasöründedir (`%AppData%\DevExpress`), repoya girmez. DevExpress kurulu değilse arayüz projesi derlenmez; diğer projeler ve testler derlenir.
- Formları Designer'da açmak için Visual Studio (DevExpress kurulumuyla gelen Visual Studio eklentisi)

### Adımlar

```powershell
# 1. LocalDB'nin kurulu olduğunu kontrol edin (MSSQLLocalDB görünmeli)
sqllocaldb info

# 2. Proje araçlarını (dotnet-ef) geri yükleyin
dotnet tool restore

# 3. Ayar dosyalarını oluşturun (appsettings.json repoda yoktur)
#    DataAccess'teki dosyayı "dotnet ef" komutları, UI'daki dosyayı uygulama kullanır.
Copy-Item src/SuSporKiralama.DataAccess/appsettings.example.json src/SuSporKiralama.DataAccess/appsettings.json
Copy-Item src/SuSporKiralama.UI/appsettings.example.json src/SuSporKiralama.UI/appsettings.json

# 4. Derleyin, veritabanını oluşturun ve örnek veriyi yükleyin
dotnet build
dotnet ef database update -p src/SuSporKiralama.DataAccess
```

`database update` örnek veriyi de yükler; tekrar çalıştırılırsa veri ikinci kez eklenmez. Sunum öncesi veriyi tazelemek için: [Demo öncesi](#demo-öncesi).

## Uygulamayı çalıştırma

Visual Studio'da **SuSporKiralama.UI** projesini başlangıç projesi yapıp çalıştırın (F5) ya da komut satırından:

```powershell
dotnet run --project src/SuSporKiralama.UI
```

Geliştirme ve sunum için örnek kullanıcılar (veritabanında şifrelerin PBKDF2 özetleri saklanır):

| Kullanıcı adı | Şifre | Rol |
|---|---|---|
| admin | Admin123! | Yönetici: tüm menüler |
| personel | Personel123! | Personel: Personel butonu ve Raporlar sayfası gizlidir |

- Veritabanı yoksa veya tabloları eskiyse uygulama sorar ve onaylanırsa kendisi kurar (`database update` ile aynı sonuç). Veritabanı sunucusuna ulaşılamazsa ne yapılacağını söyleyip kapanır.
- Beklenmeyen hatalar `%LocalAppData%\SuSporKiralama\logs\hata-yyyy-MM-dd.log` dosyasına yazılır. API anahtarı ve bağlantı dizesi loga girmez.
- Seçilen tema `%AppData%\SuSporKiralama\tema.json` dosyasında hatırlanır (varsayılan WXI).

## Ayarlar

Uygulamanın ayarları `src/SuSporKiralama.UI/appsettings.json` dosyasındadır; derlemede çıktı klasörüne kopyalanır, uygulama açılırken okunur.

| Bölüm | Açıklama |
|---|---|
| `ConnectionStrings:SuSporKiralama` | Veritabanı bağlantısı (varsayılan LocalDB) |
| `Veritabani:SqlLogla` | EF Core'un ürettiği SQL'i gösterir (varsayılan `false`) |
| `Claude` | Yapay zeka ayarları |
| `IsletmeAyarlari` | İşletme adı, adresi ve telefonu (fişin başlığında yazar); açılış ve kapanış saati (`"09:00"` / `"19:00"`, doluluk oranı bu saatlere göre hesaplanır) |

### SQL loglama

1. `src/SuSporKiralama.UI/appsettings.json` içinde ayarı açın (bölüm yoksa ekleyin):

   ```json
   "Veritabani": {
     "SqlLogla": true
   }
   ```

2. Uygulamayı Visual Studio'dan F5 ile başlatın ve **Görünüm → Çıktı** penceresinde "Çıktıyı göster: Hata Ayıkla" seçeneğini seçin. Her sorgu `SQL:` ile başlar.

Yalnızca SQL metni yazılır. Parametreler `@ad` gibi adlarıyla görünür, değerleri yazılmaz. Dosyaya kayıt yapılmaz.

### Yapay zeka anahtarı

Anahtar repoya, loga ya da hata mesajına yazılmaz. İki yol vardır, ortam değişkeni önceliklidir:

```powershell
# 1. Ortam değişkeni (önerilen). Komuttan sonra Visual Studio'yu veya terminali yeniden açın.
setx ANTHROPIC_API_KEY "sk-ant-..."

# 2. gitignore'daki src/SuSporKiralama.UI/appsettings.json içindeki Claude:ApiAnahtari alanı
```

| Ayar | Varsayılan | Açıklama |
|---|---|---|
| `Claude:ApiAnahtari` | boş | `ANTHROPIC_API_KEY` tanımlıysa o kullanılır |
| `Claude:Model` | `claude-sonnet-5-5` | Hızlı ve görece ucuz; en erken 28.09.2027'de emekliye ayrılır. Daha ucuz seçenek: `claude-haiku-5-5` |
| `Claude:Efor` | `low` | Haiku 4.5 gibi effort desteklemeyen modellerde boş bırakın |
| `Claude:ZamanAsimiSaniye` | `20` | Bu süre dolarsa kural tabanlı öneriye geçilir |

**Anahtar yoksa ne olur?** Uygulama çalışmaya devam eder: Claude'a istek gönderilmez, öneri kural tabanlı sağlayıcıdan gelir (metindeki sayılar, "ilk kez", "sakin", "kano", "çocuk" gibi ipuçları ve deneyim seviyesiyle) ve sonuçta yapay zekanın kullanılamadığı belirtilir. Doğrulama, can yeleği kuralı ve ücret hesabı her iki durumda da aynıdır.

## Demo öncesi

Örnek veri, yüklendiği ana göre kurulur: son 30 güne yayılmış iadeler ve ödemeler (biri hasarlı, biri borcu kapanmamış), biri gecikmiş iki aktif kiralama, bugün ve yarın için birer rezervasyon, bakımda ve hizmet dışı ekipman, biri pasif 11 müşteri. Veritabanı günler önce oluşturulduysa "bugün" ve "gecikmiş" değerleri eskir; sunumdan hemen önce veritabanını sıfırlayın:

```powershell
.\scripts\demo-sifirla.ps1          # onay sorar
.\scripts\demo-sifirla.ps1 -Onayla  # onay sormadan
```

Betik **veritabanındaki tüm verileri siler**, migration'larla yeniden oluşturur, örnek veriyi yükler ve sonunda kayıt sayılarını ve dashboard'da görünecek özet değerleri (bugünkü gelir, aktif, gecikmiş, bugünkü rezervasyon, bakımdaki ve müsait ekipman) yazdırır. Proje kökünden veya `scripts` klasöründen çalıştırılabilir; bağlantı dizesini `src/SuSporKiralama.DataAccess/appsettings.json`'dan okur.

- PowerShell betik çalıştırmaya izin vermiyorsa ("running scripts is disabled on this system"):

  ```powershell
  powershell -ExecutionPolicy Bypass -File scripts\demo-sifirla.ps1
  ```

- Veritabanı kullanımdaysa (çalışan uygulama veya Visual Studio'daki SQL Server Object Explorer bağlantısı) betik hiçbir şeyi silmeden durur ve neyin kapatılacağını söyler.

## Kiralama fişi

Kiralamalar ekranında bir kayıt seçip **Kayıt İşlemleri → Fiş** ile önizleme açılır; oradan yazdırılır veya PDF olarak kaydedilir. Yeni kiralama, rezervasyon, teslim ve iadeden (varsa ödemesinden) sonra uygulama "Fiş yazdırılsın mı?" diye de sorar.

| Kiralamanın durumu | Belge | İçerik |
|---|---|---|
| Rezerve | Rezervasyon Belgesi | Planlanan tarihler, tahmini ücret, teslimde alınacak depozito |
| Aktif | Teslim Fişi | Alınan depozito, tahmini ücret, kullanım kuralları, imza alanları |
| Tamamlandı | İade Fişi | Ücret, hasarlar, ödemeler, iade edilen depozito, kalan borç |

İptal edilmiş kiralamanın fişi yoktur. Üç belge aynı rapordur (`KiralamaFisiRaporu`), duruma göre bölümleri görünür. Tutarları `FisServisi` verir, rapor hesap yapmaz. Fişin başlığındaki işletme bilgileri `appsettings.json` içindeki `IsletmeAyarlari` bölümünden gelir.

## Yapay zeka özelliği

Personel, müşterinin ihtiyacını serbest metinle ve kiralama aralığını girer. Sistem o aralıkta müsait ekipmanlardan bir paket, kısa bir açıklama ve güvenlik notu önerir. Öneri kendiliğinden kiralamaya dönüşmez; personel onaylar.

**Ekranın kullanımı** (Ribbon → Yapay Zeka → Ekipman Önerisi)

1. İsteğe bağlı olarak müşteriyi seçin, ihtiyacı yazın. Başlangıç boşsa "Şimdi" kabul edilir; bitiş için 1/2/4 saat ve Gün sonu düğmeleri vardır.
2. **Öneri Al**'a basın. Yanıt beklenirken uygulama donmaz, **İptal** ile vazgeçilebilir.
3. Sonuçta ekipmanlar, tahmini ücret, depozito, açıklama ve güvenlik notu görünür. Etiket önerinin kaynağını gösterir (Claude ya da kural tabanlı); sistemin yaptığı düzeltmeler ayrıca listelenir.
4. **Bu öneriyle kiralama oluştur** dolu kiralama formunu açar. Başlangıç ileri bir zamansa rezervasyon formu açılır. Kaydedene kadar hiçbir şey kaydedilmez.

Ekranın sağ üst köşesinde API anahtarının tanımlı olup olmadığı yazar; anahtarın kendisi gösterilmez.

**Nasıl çalışır**

1. `OneriServisi` müsait ekipmanları `MusaitlikServisi`'nden alır ve sağlayıcıya müşteri metni, deneyim seviyesi ve ekipman özetlerini (kod, tür, SUP uzunluk/taşıma/tip, kano kapasitesi, yelek bedeni, birim ücret) verir.
2. Sağlayıcı (`IAiOneriSaglayici`) yalnızca ham öneri döndürür: ekipman kodları, kişi sayısı, açıklama, güvenlik notu. Claude'a Türkçe bir sistem promptu ve JSON şeması gönderilir (`output_config.format`); yanıt şemaya uymazsa hata sayılır.
3. `OneriServisi` sağlayıcıya güvenmez: müsait olmayan / listede olmayan / tekrar eden kodları atar, her kişiye bir can yeleği olacak şekilde eksikleri tamamlar, ekipman yetersizse bunu açıkça yazar. Ücret ve depozito modelden alınmaz, `UcretHesapla` ile hesaplanır. Yapılan her düzeltme sonuçta listelenir.
4. `YedekliOneriSaglayici` önce Claude'u dener; anahtar yoksa, HTTP hatasında, geçersiz yanıtta ya da zaman aşımında (varsayılan 20 sn) `KuralTabanliOneriSaglayici`'ya geçer ve sonuçta "Yapay zeka şu an kullanılamıyor, kural tabanlı öneri gösteriliyor." yazar.

## Mimari

```
Entities  ←  DataAccess  ←  Business  ←  UI
                               ↑          │
                           YapayZeka  ←───┘
```

Referanslar tek yönlüdür: Business ne arayüzü ne de yapay zeka projesini bilir. Formlar yalnızca Business arayüzleriyle çalışır; UI'da DataAccess yalnızca `Program.cs`'te kullanılır.

Bağımlılık, ER, sınıf ve durum diyagramları, OOP kavramlarının koddaki yerleri ve tasarım kararları: **[docs/MIMARI.md](docs/MIMARI.md)**

### Klasör yapısı

```
SuSporKiralama.slnx
dotnet-tools.json               dotnet-ef yerel araç sürümü
docs/PLAN.md                    11 aşamalı yol haritası
docs/MIMARI.md                  Diyagramlar, OOP tablosu, tasarım kararları
scripts/demo-sifirla.ps1        Demo öncesi veritabanını sıfırlar
scripts/setup-olustur.ps1       Kurulum paketini (setup.exe) oluşturur
installer/SuSporKiralama.iss    Inno Setup betiği
src/
├─ SuSporKiralama.Entities/     Entity sınıfları, enum'lar, soyut sınıflar
│  └─ Soyut/                    BaseEntity, Ekipman
├─ SuSporKiralama.DataAccess/   EF Core katmanı
│  ├─ Konfigurasyonlar/         Her entity için Fluent API ayarları
│  ├─ Repository/               IRepository<T>, EfRepository<T>
│  ├─ Guvenlik/                 PBKDF2 şifre özeti
│  ├─ Seed/                     Örnek veri
│  └─ Migrations/
├─ SuSporKiralama.Business/     İş kuralları, servisler, yetki, raporlar, görünen adlar
│  └─ Oneri/                    Öneri servisi, sağlayıcı arayüzü (IAiOneriSaglayici), DTO'lar
├─ SuSporKiralama.YapayZeka/    Claude, kural tabanlı ve yedekli öneri sağlayıcıları
└─ SuSporKiralama.UI/           Windows Forms + DevExpress arayüzü
   ├─ Program.cs                Composition root: DI kayıtları, açılış kontrolleri
   ├─ Altyapi/                  Form açıcı (DI kapsamı), hata yönetimi, tema ayarı, ortak liste davranışı, PNG/PDF çıktısı
   ├─ Formlar/                  Giriş formu, Ribbon ana form, ekle/düzenle, kiralama, iade, ödeme ve fiş önizleme formları
   ├─ Raporlar/                 Kiralama fişi (XtraReports)
   ├─ Yerellestirme/            DevExpress metinlerinin Türkçeleri
   └─ Ekranlar/                 Ana formda sekme olarak açılan ekranlar (Dashboard, Kiralama, Öneri, Ekipman, Müşteri, Personel)
tests/SuSporKiralama.Tests/     xUnit testleri (bellekte SQLite, sahte HTTP)
```

## Testler

```powershell
dotnet test
```

**347 test** vardır (xUnit). Ücret hesabı, kiralama akışı, müsaitlik, yetki, giriş kilidi, raporlar, fiş ve öneri doğrulaması kapsanır. Testler gerçek veritabanına ve internete ihtiyaç duymaz: bellekte SQLite, sahte HTTP ve sahte saat kullanır.

## Geliştirme süreci

Proje, dönem boyunca 11 aşamada geliştirildi ve tamamlandı.

| # | Aşama | Durum |
|---|---|---|
| 1 | İskelet + veritabanı | ✅ Tamamlandı |
| 2 | Business CRUD + test projesi | ✅ Tamamlandı |
| 3 | Kiralama akışı + ücret/kiralama testleri | ✅ Tamamlandı |
| 4 | Giriş ve raporlama | ✅ Tamamlandı |
| 5 | Yapay zeka servisi | ✅ Tamamlandı |
| 6 | DevExpress kurulumu | ✅ Tamamlandı |
| 7 | CRUD formları | ✅ Tamamlandı |
| Ara | Demo verisi | ✅ Tamamlandı |
| 8a | Kiralama ekranları (liste, kiralama, teslim, iade, ödeme, iptal) | ✅ Tamamlandı |
| 8b | Dashboard ve grafikler | ✅ Tamamlandı |
| 9 | Kiralama fişi (XtraReports), yapay zeka öneri ekranı | ✅ Tamamlandı |
| 10 | Son düzenlemeler: SQL loglama, hata yönetimi, mimari doküman, README | ✅ Tamamlandı |
| 11 | Kurulum paketi (setup.exe) | ✅ Tamamlandı |

Her aşamanın kapsamı ve tamamlanma notları: [docs/PLAN.md](docs/PLAN.md)

## Yapay zeka araçlarının kullanımı

- **Geliştirmede:** Claude Code, kodlama yardımcısı olarak kullanıldı. Mimari ve iş kuralı kararları, aşama planlaması, testler ve doğrulama geliştirici tarafından yönetildi.
- **Uygulamanın içinde:** Ekipman önerisi özelliği Claude API'yi çağırır. Modele müşterinin yazdığı ihtiyaç metni, deneyim seviyesi, kiralama süresi ve müsait ekipmanların özellikleri gönderilir; kayıtlı müşterinin adı ve telefonu gönderilmez. Model yalnızca öneri metni ve ekipman kodları üretir. Kodları uygulama doğrular, ücreti uygulama hesaplar, kiralamayı personel onaylar.

## Bilinen sınırlamalar

- **Çift rezervasyon:** Müsaitlik kontrolü ile kayıt arasında kilit yoktur. İki bilgisayar aynı ekipmanı aynı anda kaydederse çift rezervasyon oluşabilir.
- **Süresi geçmiş rezervasyon:** Planlanan bitişi geçmiş rezervasyon teslim edilemez, yalnızca iptal edilir.
- **İadeyi alan personel tutulmaz:** Fişteki "İşlemi yapan", kiralamayı başlatan personeldir.
- **Doluluk oranı ekipmanın bugünkü durumuna göre hesaplanır:** Durum geçmişi tutulmadığı için bugün hizmet dışı olan ekipman geçmiş dönemlerin hesabına da katılmaz.
- **Can yeleği bedeni eşleştirilmez:** Uygulama kişi sayısı kadar yelek olmasını denetler, bedenin uygunluğuna personel karar verir.

## Gelecek geliştirmeler

- Müsaitlik kontrolü ve kaydı tek bir serializable transaction'da yaparak çok kullanıcılı kullanımı güvenli hâle getirmek
- Can yeleğini kişinin bedenine göre eşleştirmek
- Müşterinin internetten rezervasyon yapabilmesi
- İadeyi alan personeli ve ekipman durum geçmişini kaydetmek
