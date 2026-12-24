# SuSporKiralama

Su sporları ekipmanı (SUP board, kano, can yeleği) kiralama otomasyonu.
Nesne Tabanlı Programlama dersi dönem projesi; katmanlı mimaride C# ile geliştirilmektedir.

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / platform | C#, .NET 10 |
| Veri erişimi | Entity Framework Core 10 (Code First, Fluent API, migration) |
| Veritabanı | SQL Server LocalDB |
| Arayüz | Windows Forms + DevExpress 26.1 (RibbonForm, XtraForm, DocumentManager, WXI teması) |
| Bağımlılıkların bağlanması | Microsoft.Extensions.DependencyInjection (composition root: `Program.cs`) |
| Yapay zeka | Claude API (Messages API, HttpClient) ile ekipman önerisi; internet yoksa kural tabanlı yedek |

## Kurulum

### Gereksinimler

- .NET 10 SDK
- SQL Server Express LocalDB (Visual Studio Installer → Tek tek bileşenler → "SQL Server Express LocalDB")
- **DevExpress 26.1** (WinForms bileşenleri) kurulu olmalı: arayüz projesi DevExpress paketlerini kurulumla gelen yerel NuGet kaynağından ("DevExpress 26.1 Local") alır. Lisans anahtarı kullanıcının kendi klasöründedir (`%AppData%\DevExpress`), repoya girmez. DevExpress kurulu değilse arayüz projesi derlenmez; diğer projeler ve testler derlenir.
- Formları Designer'da açmak için Visual Studio (DevExpress kurulumuyla gelen Visual Studio eklentisi)

```powershell
# 1. LocalDB'nin kurulu olduğunu kontrol edin (MSSQLLocalDB görünmeli)
sqllocaldb info

# 2. Proje araçlarını (dotnet-ef) geri yükleyin
dotnet tool restore

# 3. Bağlantı ayarlarını oluşturun (appsettings.json repoda yoktur)
#    DataAccess'teki dosyayı "dotnet ef" komutları, UI'daki dosyayı uygulama kullanır.
Copy-Item src/SuSporKiralama.DataAccess/appsettings.example.json src/SuSporKiralama.DataAccess/appsettings.json
Copy-Item src/SuSporKiralama.UI/appsettings.example.json src/SuSporKiralama.UI/appsettings.json

# 4. Derleyin, veritabanını oluşturun ve örnek veriyi yükleyin
dotnet build
dotnet ef database update -p src/SuSporKiralama.DataAccess
```

`database update` örnek veriyi de yükler; tekrar çalıştırılırsa veri ikinci kez eklenmez. Sunum öncesi veriyi tazelemek için: [Demo öncesi](#demo-öncesi).

### Örnek kullanıcılar (geliştirme amaçlı)

> Bu şifreler yalnızca geliştirme ve sunum içindir. Veritabanında düz hâlleri değil, PBKDF2 özetleri saklanır.

| Kullanıcı adı | Şifre | Rol |
|---|---|---|
| admin | Admin123! | Admin |
| personel | Personel123! | Personel |

## Uygulamayı çalıştırma

1. Kurulum adımlarını tamamlayın (özellikle `src/SuSporKiralama.UI/appsettings.json` dosyası ve `dotnet ef database update`). UI'daki `appsettings.json` derlemede çıktı klasörüne kopyalanır.
2. Visual Studio'da **SuSporKiralama.UI** projesini başlangıç projesi yapıp çalıştırın (F5) ya da komut satırından:

   ```powershell
   dotnet run --project src/SuSporKiralama.UI
   ```

3. Giriş ekranında yukarıdaki [örnek kullanıcılardan](#örnek-kullanıcılar-geliştirme-amaçlı) biriyle giriş yapın. Admin tüm menüleri görür; Personel rolünde Personel butonu ve Raporlar sayfası gizlidir.

| `appsettings.json` bölümü | Açıklama |
|---|---|
| `ConnectionStrings:SuSporKiralama` | Veritabanı bağlantısı (varsayılan LocalDB) |
| `Claude` | Yapay zeka ayarları (aşağıda) |
| `IsletmeAyarlari` | İşletme adı, adresi ve telefonu (fişin başlığında yazar); açılış/kapanış saati (`"09:00"` / `"19:00"`, doluluk oranı bu saatlere göre hesaplanır) |

- Veritabanına ulaşılamazsa uygulama açılırken bağlantı dizesini ve LocalDB'yi kontrol etmenizi söyleyip kapanır.
- Beklenmeyen hatalar `bin/.../logs/hata-yyyy-MM-dd.log` dosyasına yazılır (gitignore'da; API anahtarı loga girmez).
- Seçilen tema `%AppData%\SuSporKiralama\tema.json` dosyasında hatırlanır (varsayılan WXI).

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

## Klasör yapısı

```
SuSporKiralama.slnx
dotnet-tools.json               dotnet-ef yerel araç sürümü
docs/PLAN.md                    10 aşamalı yol haritası
scripts/demo-sifirla.ps1        Demo öncesi veritabanını sıfırlar
src/
├─ SuSporKiralama.Entities/     Entity sınıfları, enum'lar, soyut sınıflar
│  └─ Soyut/                    BaseEntity, Ekipman
├─ SuSporKiralama.DataAccess/   EF Core katmanı
│  ├─ Konfigurasyonlar/         Her entity için Fluent API ayarları
│  ├─ Repository/               IRepository<T>, EfRepository<T>
│  ├─ Guvenlik/                 PBKDF2 şifre özeti
│  ├─ Seed/                     Örnek veri
│  └─ Migrations/
├─ SuSporKiralama.Business/     İş kuralları, servisler, yetki, raporlar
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

Referans yönü: `DataAccess → Entities`, `Business → DataAccess + Entities`, `YapayZeka → Business`, `UI → Business + YapayZeka + DataAccess + Entities`. Business ne YapayZeka'yı ne de UI'ı bilir. UI'da DataAccess yalnızca `Program.cs`'teki DI kayıtları için kullanılır; formlar yalnızca Business arayüzleriyle çalışır.

## Kiralama fişi

Kiralamalar ekranında bir kayıt seçip **Kayıt İşlemleri → Fiş** ile önizleme açılır; oradan yazdırılır veya PDF olarak kaydedilir. Yeni kiralama, rezervasyon, teslim ve iadeden (varsa ödemesinden) sonra uygulama "Fiş yazdırılsın mı?" diye de sorar.

| Kiralamanın durumu | Belge | İçerik |
|---|---|---|
| Rezerve | Rezervasyon Belgesi | Planlanan tarihler, tahmini ücret, teslimde alınacak depozito |
| Aktif | Teslim Fişi | Alınan depozito, tahmini ücret, kullanım kuralları, imza alanları |
| Tamamlandı | İade Fişi | Ücret, hasarlar, ödemeler, iade edilen depozito, kalan borç |

İptal edilmiş kiralamanın fişi yoktur. Üç belge aynı rapordur (`KiralamaFisiRaporu`), duruma göre bölümleri görünür. Tutarları `FisServisi` verir, rapor hesap yapmaz. Fişin başlığındaki işletme bilgileri `appsettings.json` içindeki `IsletmeAyarlari` bölümünden gelir.

## Yapay zeka özelliği

Personel, müşterinin ihtiyacını serbest metinle (ör. "2 kişiyiz, ilk kez deneyeceğiz, sakin bir şey istiyoruz") ve kiralama aralığını girer; isteğe bağlı olarak kayıtlı bir müşteri seçer (deneyim seviyesi dikkate alınır). Sistem o aralıkta müsait ekipmanlardan bir paket, kısa bir açıklama ve güvenlik notu önerir. Öneri otomatik olarak kiralamaya dönüşmez; personel onaylar.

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

Bileşenler arayüz projesinin `Program.cs` dosyasında DI ile şöyle bağlanır:

```csharp
var claudeAyarlari = ClaudeAyarlari.Yukle(klasor);
servisler.AddSingleton<IAiOneriSaglayici>(sp => new YedekliOneriSaglayici(
    new ClaudeAiOneriSaglayici(new HttpClient(), claudeAyarlari),
    new KuralTabanliOneriSaglayici(),
    claudeAyarlari.ZamanAsimi,
    sp.GetRequiredService<TimeProvider>()));
servisler.AddScoped<IOneriServisi, OneriServisi>();
```

**API anahtarı nasıl ayarlanır**

Anahtar repoya, loga ya da hata mesajına yazılmaz. İki yol vardır (ilk bulunan kullanılır):

```powershell
# 1. Ortam değişkeni (önerilen)
setx ANTHROPIC_API_KEY "sk-ant-..."

# 2. gitignore'daki appsettings.json içindeki "Claude" bölümü
#    (appsettings.example.json'ı kopyalayıp ApiAnahtari alanını doldurun)
```

| Ayar | Varsayılan | Açıklama |
|---|---|---|
| `Claude:ApiAnahtari` | boş | `ANTHROPIC_API_KEY` tanımlıysa o kullanılır |
| `Claude:Model` | `claude-sonnet-5-5` | Hızlı ve görece ucuz; en erken 28.09.2027'de emekliye ayrılır. Daha ucuz seçenek: `claude-haiku-5-5` |
| `Claude:Efor` | `low` | Haiku 4.5 gibi effort desteklemeyen modellerde boş bırakın |
| `Claude:ZamanAsimiSaniye` | `20` | Bu süre dolarsa kural tabanlı öneriye geçilir |

**Anahtar yoksa ne olur?** Uygulama çalışmaya devam eder: Claude'a istek gönderilmez, öneri kural tabanlı sağlayıcıdan gelir (metindeki sayılar, "ilk kez", "sakin", "kano", "çocuk" gibi ipuçları ve deneyim seviyesiyle) ve sonuçta yapay zekanın kullanılamadığı belirtilir. Doğrulama, can yeleği kuralı ve ücret hesabı her iki durumda da aynıdır.

## Geliştirme süreci

Proje, dönem boyunca 10 aşamada geliştirilmektedir.

| # | Aşama | Durum |
|---|---|---|
| 1 | İskelet + veritabanı | ✅ Tamamlandı |
| 2 | Business CRUD + test projesi | ✅ Tamamlandı |
| 3 | Kiralama akışı + ücret/kiralama testleri | ✅ Tamamlandı |
| 4 | Giriş ve raporlama | ✅ Tamamlandı |
| 5 | Yapay zeka servisi | ✅ Tamamlandı |
| 6 | DevExpress kurulumu | ✅ Tamamlandı |
| 7 | CRUD formları | ✅ Tamamlandı |
| Ara | Demo verisi (SQL loglama ve diyagramlar 10. aşamaya kaldı) | ✅ Tamamlandı |
| 8a | Kiralama ekranları (liste, kiralama, teslim, iade, ödeme, iptal) | ✅ Tamamlandı |
| 8b | Dashboard ve grafikler | ✅ Tamamlandı |
| 9 | Kiralama fişi (XtraReports), yapay zeka öneri ekranı | ✅ Tamamlandı |
| 10 | Son düzenlemeler | ⏳ Planlandı |

Her aşamanın kapsamı ve tamamlanma notları için: [docs/PLAN.md](docs/PLAN.md)
