# Mimari

SuSporKiralama'nın katmanları, veritabanı şeması, sınıf ilişkileri ve tasarım kararları. Diyagramlar Mermaid ile yazılmıştır, GitHub bunları otomatik çizer. Sınıf diyagramlarında yalnızca konuyu anlatan üyeler gösterilir.

1. [Genel bakış](#1-genel-bakış)
2. [Proje bağımlılıkları](#2-proje-bağımlılıkları)
3. [Veritabanı (ER diyagramı)](#3-veritabanı-er-diyagramı)
4. [Sınıf diyagramları](#4-sınıf-diyagramları)
5. [Kiralama durum diyagramı](#5-kiralama-durum-diyagramı)
6. [OOP kavramları nerede kullanıldı](#6-oop-kavramları-nerede-kullanıldı)
7. [Önemli tasarım kararları](#7-önemli-tasarım-kararları)

## 1. Genel bakış

Bir işlem katmanlardan şu sırayla geçer: form, Business arayüzünü çağırır → servis yetkiyi ve iş kurallarını denetler → entity kendi durumunu ve tutarını hesaplar → repository değişikliği EF Core ile kaydeder. Hata olursa Business anlamlı bir exception fırlatır, arayüz mesajını gösterir.

| Proje | Sorumluluğu |
|---|---|
| `SuSporKiralama.Entities` | Entity sınıfları, enum'lar, ücret hesabı, kiralamanın durum makinesi |
| `SuSporKiralama.DataAccess` | EF Core DbContext, tablo eşlemeleri, migration'lar, repository, örnek veri, şifre özeti |
| `SuSporKiralama.Business` | İş kuralları, yetki, giriş, raporlar, fiş verisi, öneri doğrulaması |
| `SuSporKiralama.YapayZeka` | Öneri sağlayıcıları: Claude, kural tabanlı, yedekli |
| `SuSporKiralama.UI` | Windows Forms + DevExpress arayüzü ve composition root |
| `SuSporKiralama.Tests` | xUnit testleri (bellekte SQLite, sahte HTTP, sahte saat) |

## 2. Proje bağımlılıkları

Oklar proje referansıdır: `A --> B`, A'nın B'yi bildiğini gösterir.

```mermaid
flowchart TD
    UI["SuSporKiralama.UI<br/>net10.0-windows, DevExpress"]
    YZ["SuSporKiralama.YapayZeka"]
    BUS["SuSporKiralama.Business"]
    DA["SuSporKiralama.DataAccess<br/>EF Core"]
    ENT["SuSporKiralama.Entities"]
    TEST["SuSporKiralama.Tests<br/>xUnit"]

    UI --> BUS
    UI --> YZ
    UI -->|"yalnızca Program.cs"| DA
    UI --> ENT
    YZ --> BUS
    BUS --> DA
    BUS --> ENT
    DA --> ENT
    TEST --> BUS
    TEST --> YZ
```

- Tersine referans yoktur: Business ne arayüzü ne de yapay zeka projesini bilir. Yapay zekayı yalnızca kendi tanımladığı `IAiOneriSaglayici` arayüzü üzerinden kullanır.
- Testler DataAccess ve Entities'e Business üzerinden dolaylı olarak erişir.

## 3. Veritabanı (ER diyagramı)

Her tabloda `BaseEntity`'den gelen `Id` (birincil anahtar) ve `OlusturmaTarihi` vardır.

```mermaid
erDiagram
    Musteriler ||--o{ Kiralamalar : "yapar"
    Personeller ||--o{ Kiralamalar : "baslatir"
    Kiralamalar ||--o{ KiralamaDetaylari : "icerir"
    Ekipmanlar ||--o{ KiralamaDetaylari : "kiralanir"
    KiralamaDetaylari ||--o{ HasarKayitlari : "hasar"
    Kiralamalar ||--o{ Odemeler : "odenir"

    Musteriler {
        int Id PK
        datetime2 OlusturmaTarihi
        nvarchar Ad
        nvarchar Soyad
        nvarchar Telefon UK
        nvarchar Eposta "null olabilir"
        nvarchar DeneyimSeviyesi
        nvarchar Notlar "null olabilir"
        bit AktifMi
    }
    Personeller {
        int Id PK
        datetime2 OlusturmaTarihi
        nvarchar AdSoyad
        nvarchar KullaniciAdi UK
        nvarchar SifreHash "PBKDF2 ozeti"
        nvarchar Rol
        bit AktifMi
    }
    Ekipmanlar {
        int Id PK
        datetime2 OlusturmaTarihi
        nvarchar EkipmanTipi "discriminator"
        nvarchar Kod UK
        nvarchar Marka
        nvarchar Model
        nvarchar Durum
        decimal BirimUcret
        decimal DepozitoTutari
        int UzunlukCm "yalniz SupBoard"
        int MaxTasimaKg "yalniz SupBoard"
        nvarchar Tip "yalniz SupBoard"
        int KisiKapasitesi "yalniz Kano"
        nvarchar Beden "yalniz CanYelegi"
    }
    Kiralamalar {
        int Id PK
        datetime2 OlusturmaTarihi
        int MusteriId FK
        int PersonelId FK
        datetime2 BaslangicZamani
        datetime2 PlanlananBitisZamani
        datetime2 GercekBitisZamani "iadeye kadar null"
        nvarchar Durum
        decimal ToplamUcret "iadeye kadar null"
        decimal DepozitoTutari
        nvarchar DepozitoDurumu
        decimal DepozitoMahsupTutari
    }
    KiralamaDetaylari {
        int Id PK
        datetime2 OlusturmaTarihi
        int KiralamaId FK
        int EkipmanId FK
        decimal UygulananBirimUcret
        decimal HesaplananUcret "iadeye kadar null"
    }
    HasarKayitlari {
        int Id PK
        datetime2 OlusturmaTarihi
        int KiralamaDetayId FK
        nvarchar Aciklama
        decimal HasarBedeli
        datetime2 KayitTarihi
    }
    Odemeler {
        int Id PK
        datetime2 OlusturmaTarihi
        int KiralamaId FK
        decimal Tutar
        nvarchar OdemeTipi
        datetime2 OdemeTarihi
        nvarchar Aciklama "null olabilir"
    }
```

**TPH (Table-Per-Hierarchy):** `SupBoard`, `Kano` ve `CanYelegi` tek tabloda, `Ekipmanlar`'da tutulur. Satırın türünü `EkipmanTipi` sütunu (discriminator) belirtir; değeri sınıf adıdır. Bir türe özgü sütunlar diğer türlerin satırlarında NULL kalır.

| İlişki | Silme davranışı | Neden |
|---|---|---|
| Musteriler → Kiralamalar | Restrict | Kiralama geçmişi olan müşteri silinmez, pasife alınır |
| Personeller → Kiralamalar | Restrict | İşlemi kimin yaptığı korunur, personel pasife alınır |
| Ekipmanlar → KiralamaDetaylari | Restrict | Kiralanmış ekipman silinmez, Hizmet Dışı yapılır |
| Kiralamalar → Odemeler | Restrict | Ödeme mali kayıttır, kiralamayla birlikte kaybolmamalı |
| Kiralamalar → KiralamaDetaylari | Cascade | Detay satırı kiralamasız anlamsızdır |
| KiralamaDetaylari → HasarKayitlari | Cascade | Hasar kaydı satırın parçasıdır |

Ek dizinler: `KiralamaDetaylari (KiralamaId, EkipmanId)` benzersizdir, aynı ekipman bir kiralamaya iki kez eklenemez. `Kiralamalar (Durum, BaslangicZamani)` müsaitlik ve rapor sorgularını hızlandırır.

## 4. Sınıf diyagramları

### a) Entity hiyerarşisi

`UcretHesapla(sure, birimUcret)` soyuttur ve her ekipman türü kendi kuralıyla override eder.

```mermaid
classDiagram
    direction TB
    class BaseEntity {
        <<abstract>>
        +int Id
        +DateTime OlusturmaTarihi
    }
    class Ekipman {
        <<abstract>>
        +string Kod
        +EkipmanDurumu Durum
        +decimal BirimUcret
        +decimal DepozitoTutari
        +TasidigiKisiSayisi() int
        +UcretHesapla(TimeSpan sure) decimal
        +UcretHesapla(TimeSpan sure, decimal birimUcret)* decimal
        #GirdileriDogrula(TimeSpan sure, decimal birimUcret)$ void
    }
    class SupBoard {
        +int UzunlukCm
        +int MaxTasimaKg
        +SupBoardTipi Tip
        +UcretHesapla(TimeSpan sure, decimal birimUcret) decimal
    }
    class Kano {
        +int KisiKapasitesi
        +UcretHesapla(TimeSpan sure, decimal birimUcret) decimal
    }
    class CanYelegi {
        +Beden Beden
        +UcretHesapla(TimeSpan sure, decimal birimUcret) decimal
    }
    class Musteri {
        +string AdSoyad
        +string Telefon
        +DeneyimSeviyesi DeneyimSeviyesi
        +bool AktifMi
    }
    class Personel {
        +string KullaniciAdi
        +string SifreHash
        +Rol Rol
        +bool AktifMi
    }
    class Kiralama {
        +KiralamaDurumu Durum
        +decimal KalanBorc
        +TeslimEt(DateTime an) void
        +Tamamla(DateTime an) void
        +IptalEt() void
        +GecikmeSuresi(DateTime simdi) TimeSpan
        +DepozitoMahsupHesapla(decimal depozito, decimal hasarBedeli)$ tuple
    }
    class KiralamaDetay {
        +decimal UygulananBirimUcret
        +decimal HesaplananUcret
    }
    class HasarKaydi {
        +string Aciklama
        +decimal HasarBedeli
    }
    class Odeme {
        +decimal Tutar
        +OdemeTipi OdemeTipi
    }

    BaseEntity <|-- Ekipman
    BaseEntity <|-- Musteri
    BaseEntity <|-- Personel
    BaseEntity <|-- Kiralama
    BaseEntity <|-- KiralamaDetay
    BaseEntity <|-- HasarKaydi
    BaseEntity <|-- Odeme
    Ekipman <|-- SupBoard
    Ekipman <|-- Kano
    Ekipman <|-- CanYelegi
    Musteri "1" --> "*" Kiralama
    Personel "1" --> "*" Kiralama
    Kiralama "1" *-- "*" KiralamaDetay
    Kiralama "1" --> "*" Odeme
    KiralamaDetay "*" --> "1" Ekipman
    KiralamaDetay "1" *-- "*" HasarKaydi

    note for SupBoard "Saatlik: süre tam saate yukarı yuvarlanır"
    note for Kano "4 saatlik blok: blok sayısı yukarı yuvarlanır"
    note for CanYelegi "Sabit ücret: süreden bağımsız"
```

`TasidigiKisiSayisi` kodda salt okunur bir `virtual` property'dir: can yeleğinde 0, SUP'ta 1, kanoda kişi kapasitesi.

### b) Servis hiyerarşisi

`CrudServisiTemel<T>` Ekle, Guncelle ve Sil akışını sabitler (Template Method). Alt servisler yalnızca kanca metotlarını doldurur.

```mermaid
classDiagram
    direction TB
    class ICrudServisi~T~ {
        <<interface>>
        +TumunuGetir() List~T~
        +IdIleGetir(int id) T
        +Ekle(T entity) void
        +Guncelle(T entity) void
        +Sil(int id) void
    }
    class CrudServisiTemel~T~ {
        <<abstract>>
        #IRepository~T~ Repository
        #IYetkiServisi Yetki
        #EntityAdi()* string
        #YonetimIslemi()* Islem
        +Ekle(T entity) void
        +Guncelle(T entity) void
        +Sil(int id) void
        #GuncellemeAkisi(T entity) void
        #EklemeOncesiKontrol(T entity) void
        #GuncellemeOncesiKontrol(T entity) void
        #SilmeOncesiKontrol(T entity)* void
    }
    class IRepository~T~ {
        <<interface>>
        +GetById(int id) T
        +Find(kosul, iliskiler) List~T~
        +Query() IQueryable~T~
        +SaveChanges() int
    }
    class EfRepository~T~
    class IEkipmanServisi {
        <<interface>>
        +FiyatGuncelle(int id, decimal ucret) void
        +DurumDegistir(int id, EkipmanDurumu durum) void
    }
    class IMusteriServisi {
        <<interface>>
        +Ara(string metin) List~Musteri~
        +AktifMusteriler() List~Musteri~
    }
    class IPersonelServisi {
        <<interface>>
        +SifreDegistir(int id, string sifre) void
        +AktiflikDegistir(int id, bool aktif) void
    }
    class EkipmanServisi
    class MusteriServisi
    class PersonelServisi

    ICrudServisi~T~ <|.. CrudServisiTemel~T~
    ICrudServisi~T~ <|-- IEkipmanServisi
    ICrudServisi~T~ <|-- IMusteriServisi
    ICrudServisi~T~ <|-- IPersonelServisi
    CrudServisiTemel~T~ <|-- EkipmanServisi
    CrudServisiTemel~T~ <|-- MusteriServisi
    CrudServisiTemel~T~ <|-- PersonelServisi
    IEkipmanServisi <|.. EkipmanServisi
    IMusteriServisi <|.. MusteriServisi
    IPersonelServisi <|.. PersonelServisi
    CrudServisiTemel~T~ --> IRepository~T~
    IRepository~T~ <|.. EfRepository~T~
```

`EntityAdi` ve `YonetimIslemi` kodda `abstract` property'dir.

Diğer servisler bu hiyerarşiye bilerek girmez: genel Guncelle ve Sil, kiralamanın kurallarını atlatmaya izin verirdi.

```mermaid
classDiagram
    direction LR
    class IKiralamaServisi {
        <<interface>>
        +RezervasyonOlustur() Kiralama
        +KiralamaBaslat() Kiralama
        +TeslimEt() void
        +IadeAl() void
        +IptalEt() void
        +OdemeEkle() Odeme
        +KiralamaOnizle() KiralamaOnizlemesi
        +IadeOnizle() IadeOnizlemesi
    }
    class IMusaitlikServisi {
        <<interface>>
        +MusaitMi() bool
        +MusaitEkipmanlariGetir~TEkipman~() List~TEkipman~
    }
    class IFisServisi {
        <<interface>>
        +FisGetir(int kiralamaId) KiralamaFisi
    }
    class IRaporServisi {
        <<interface>>
        +GunlukGelirler() List~GunlukGelir~
        +AylikGelirler() List~AylikGelir~
        +EnCokKiralananlar() List~EkipmanKiralamaIstatistigi~
        +DolulukOranlari() List~DolulukOrani~
        +DashboardOzeti() DashboardOzeti
    }
    class IGirisServisi {
        <<interface>>
        +GirisYap(string kullaniciAdi, string sifre) void
        +CikisYap() void
    }
    class IYetkiServisi {
        <<interface>>
        +YetkiKontrol(Islem islem) void
        +YetkisiVarMi(Islem islem) bool
    }
    class IOturum {
        <<interface>>
        +int PersonelId
        +Rol Rol
    }
    class KiralamaServisi
    class MusaitlikServisi
    class FisServisi
    class RaporServisi
    class GirisServisi
    class YetkiServisi
    class Oturum
    class GirisDenemeSayaci

    IKiralamaServisi <|.. KiralamaServisi
    IMusaitlikServisi <|.. MusaitlikServisi
    IFisServisi <|.. FisServisi
    IRaporServisi <|.. RaporServisi
    IGirisServisi <|.. GirisServisi
    IYetkiServisi <|.. YetkiServisi
    IOturum <|.. Oturum
    KiralamaServisi --> IMusaitlikServisi
    KiralamaServisi --> IYetkiServisi
    KiralamaServisi --> IOturum
    FisServisi --> IYetkiServisi
    RaporServisi --> IYetkiServisi
    YetkiServisi --> IOturum
    GirisServisi --> Oturum : açar ve kapatır
    GirisServisi --> GirisDenemeSayaci
```

### c) Exception hiyerarşisi

Arayüz yalnızca `IsKuraliException`'ı tanır: mesajını uyarı olarak gösterir. Bunun dışındaki her hata beklenmeyen hatadır, loga yazılır.

```mermaid
classDiagram
    direction TB
    class Exception
    class IsKuraliException {
        <<abstract>>
    }
    class BenzersizlikIhlaliException {
        +string AlanAdi
        +string Deger
    }
    class KayitBulunamadiException {
        +string EntityAdi
        +int Id
    }
    Exception <|-- IsKuraliException
    IsKuraliException <|-- DogrulamaException
    IsKuraliException <|-- BenzersizlikIhlaliException
    IsKuraliException <|-- KayitBulunamadiException
    IsKuraliException <|-- IliskiliKayitVarException
    IsKuraliException <|-- IslemYapilamazException
    IsKuraliException <|-- YetkisizIslemException
    IsKuraliException <|-- GirisBasarisizException
    Exception <|-- AiSaglayiciException
    note for AiSaglayiciException "YapayZeka projesinde. İş kuralı hatası değildir,<br/>YedekliOneriSaglayici yakalayıp yedeğe geçer"
```

### d) Öneri sağlayıcıları (Strategy ve Decorator)

```mermaid
classDiagram
    direction TB
    class IOneriServisi {
        <<interface>>
        +OneriAlAsync(OneriIstegi istek, CancellationToken iptal) Task~OneriSonucu~
    }
    class OneriServisi {
        -KodlariDogrula()
        -CanYelekleriniTamamla()$
        -TasimaKapasitesiYeterli()$
    }
    class IAiOneriSaglayici {
        <<interface>>
        +OneriUretAsync(OneriGirdisi girdi, CancellationToken iptal) Task~HamOneri~
    }
    class ClaudeAiOneriSaglayici {
        -HttpClient http
        -ClaudeAyarlari ayarlar
    }
    class KuralTabanliOneriSaglayici
    class YedekliOneriSaglayici {
        -IAiOneriSaglayici asil
        -IAiOneriSaglayici yedek
        -TimeSpan zamanAsimi
    }
    IOneriServisi <|.. OneriServisi
    OneriServisi --> IAiOneriSaglayici : Strategy
    IAiOneriSaglayici <|.. ClaudeAiOneriSaglayici
    IAiOneriSaglayici <|.. KuralTabanliOneriSaglayici
    IAiOneriSaglayici <|.. YedekliOneriSaglayici
    YedekliOneriSaglayici o-- "2" IAiOneriSaglayici : sarar (Decorator)
```

- **Strategy:** `OneriServisi` hangi sağlayıcının çalıştığını bilmez.
- **Decorator:** `YedekliOneriSaglayici` aynı arayüzü uygular, asıl sağlayıcıyı sarar ve ona zaman aşımı ile yedeğe geçişi ekler.

### e) Arayüz

**Composition root ve DI ömürleri.** Nesneler yalnızca `Program.cs`'te birbirine bağlanır. `FormAcici` her form veya ekran için yeni bir kapsam (scope) açar; form kapanınca kapsam ve içindeki DbContext de kapanır.

```mermaid
flowchart LR
    P["Program.cs<br/>composition root"]
    subgraph S1["Singleton: uygulama boyunca tek"]
        A1["Oturum / IOturum"]
        A2["IYetkiServisi"]
        A3["GirisDenemeSayaci"]
        A4["TimeProvider, IsletmeAyarlari,<br/>ClaudeAyarlari, UygulamaBilgisi"]
        A5["FormAcici"]
        A6["IAiOneriSaglayici"]
    end
    subgraph S2["Scoped: her form kapsamında bir tane"]
        B1["SuSporKiralamaDbContext"]
        B2["IRepository"]
        B3["Giriş, müşteri, ekipman, personel, müsaitlik,<br/>kiralama, fiş, rapor ve öneri servisleri"]
    end
    subgraph S3["Transient: her açılışta yeni"]
        C1["Formlar ve ekranlar"]
    end
    P --> S1
    P --> S2
    P --> S3
    A5 -->|"kapsam açar"| C1
    C1 --> B3
    B3 --> B2
    B2 --> B1
```

**Ekranlar ve `EkranYardimcisi` (kompozisyon).** Liste ekranlarının ortak bir taban sınıfı yoktur; ortak davranışı statik `EkranYardimcisi`'nden alırlar. Ana form ekranları `IKayitEkrani` üzerinden tanır.

```mermaid
classDiagram
    direction TB
    class IKayitEkrani {
        <<interface>>
        +IslemGorunur(KayitIslemi islem) bool
        +IslemEtkin(KayitIslemi islem) bool
        +EkranaDonuldu() void
        +Calistir(KayitIslemi islem) void
    }
    class EkranYardimcisi {
        <<static>>
        +ListeHazirla(GridView gorunum, Action duzenle)$ void
        +Yukle(GridView gorunum, object satirlar, int seciliId)$ void
        +ExcelAktar(GridControl grid, string dosyaAdi)$ void
        +Onayla(string soru)$ bool
        +Dene(Action islem)$ bool
    }
    class HataYoneticisi {
        <<static>>
        +Baglan()$ void
        +Isle(Exception hata)$ void
        +Kaydet(Exception hata)$ void
        +Gizle(string deger)$ void
    }
    class FormAcici {
        +Olustur~T~() T
        +Calistir~TServis~(Action islem) void
        +Getir~TServis, TSonuc~(Func islem) TSonuc
        +GetirAsync~TServis, TSonuc~(Func islem) Task~TSonuc~
    }
    RibbonForm <|-- AnaForm
    XtraUserControl <|-- EkipmanEkrani
    XtraUserControl <|-- MusteriEkrani
    XtraUserControl <|-- PersonelEkrani
    XtraUserControl <|-- KiralamaEkrani
    XtraUserControl <|-- DashboardEkrani
    XtraUserControl <|-- OneriEkrani
    IKayitEkrani <|.. EkipmanEkrani
    IKayitEkrani <|.. MusteriEkrani
    IKayitEkrani <|.. PersonelEkrani
    IKayitEkrani <|.. KiralamaEkrani
    IKayitEkrani <|.. DashboardEkrani
    AnaForm --> IKayitEkrani : aktif sekme
    AnaForm --> FormAcici
    EkipmanEkrani ..> EkranYardimcisi
    MusteriEkrani ..> EkranYardimcisi
    PersonelEkrani ..> EkranYardimcisi
    KiralamaEkrani ..> EkranYardimcisi
    DashboardEkrani ..> EkranYardimcisi
    OneriEkrani ..> EkranYardimcisi
    EkranYardimcisi ..> HataYoneticisi
```

**Localizer'lar.** DevExpress'in İngilizce metinleri `GetLocalizedString` override edilerek Türkçeleştirilir. Çevrilmeyen kimlikler `base`'e, yani İngilizce varsayılana düşer.

```mermaid
classDiagram
    direction LR
    class TurkceArayuz {
        <<static>>
        +Uygula()$ void
    }
    class TurkceEditorLocalizer {
        +GetLocalizedString(StringId id) string
    }
    class TurkceGridLocalizer {
        +GetLocalizedString(GridStringId id) string
    }
    class TurkceBarLocalizer {
        +GetLocalizedString(BarString id) string
    }
    class TurkceLayoutLocalizer {
        +GetLocalizedString(LayoutStringId id) string
    }
    class TurkceFiltreLocalizer {
        +GetLocalizedString(FilteringLocalizerStringId id) string
    }
    class TurkceFiltreArayuzuLocalizer {
        +GetLocalizedString(FilterUIElementLocalizerStringId id) string
    }
    class TurkceOnizlemeLocalizer {
        +GetLocalizedString(PreviewStringId id) string
    }
    class TurkceDosyaPenceresiLocalizer {
        +GetLocalizedString(DialogsStringId id) string
    }
    Localizer <|-- TurkceEditorLocalizer
    GridLocalizer <|-- TurkceGridLocalizer
    BarLocalizer <|-- TurkceBarLocalizer
    LayoutLocalizer <|-- TurkceLayoutLocalizer
    FilteringLocalizer <|-- TurkceFiltreLocalizer
    FilterUIElementLocalizer <|-- TurkceFiltreArayuzuLocalizer
    PreviewLocalizer <|-- TurkceOnizlemeLocalizer
    DialogsLocalizer <|-- TurkceDosyaPenceresiLocalizer
    TurkceArayuz ..> Localizer : Active atar
```

`TurkceArayuz.Uygula` sekiz localizer'ın tamamını etkinleştirir; diyagramda okunurluk için tek ok çizilmiştir.

**Kiralama fişi.** Tutarlar Business'tan hazır gelir, rapor hesap yapmaz.

```mermaid
flowchart LR
    F["FisOnizlemeFormu"] -->|"FisGetir(id)"| S["IFisServisi"]
    S -->|"KiralamaFisi"| F
    F -->|"Yukle(fis)"| R["KiralamaFisiRaporu<br/>XtraReport"]
    R -->|"Olustur(fis)"| G["FisGorunumu<br/>okunur metinler"]
    R --> B{"Durum"}
    B -->|"Rezerve"| B1["Rezervasyon Belgesi"]
    B -->|"Aktif"| B2["Teslim Fişi"]
    B -->|"Tamamlandı"| B3["İade Fişi"]
```

## 5. Kiralama durum diyagramı

Geçişler yalnızca `Kiralama` entity'sinin metotlarıyla yapılır (`Durum` private set'tir). Geçersiz geçişte `InvalidOperationException` fırlatılır, servis bunu `IslemYapilamazException`'a çevirir.

```mermaid
stateDiagram-v2
    [*] --> Rezerve : new Kiralama(...)
    Rezerve --> Aktif : TeslimEt(an)
    Rezerve --> IptalEdildi : IptalEt()
    Aktif --> Tamamlandi : Tamamla(an)
    Tamamlandi --> [*]
    IptalEdildi --> [*]
    note right of Aktif
        Depozito alınır, ekipman Kirada olur
    end note
    note right of Tamamlandi
        Ücret ve mahsup hesaplanır,
        ekipman Müsait veya Bakımda olur
    end note
```

- Kapıdan kiralama (`KiralamaServisi.KiralamaBaslat`) aynı yolu izler: kiralama oluşturulur ve hemen `TeslimEt` çağrılır.
- "Gecikmiş" ayrı bir durum değildir: planlanan bitişi geçmiş aktif kiralamadır.

## 6. OOP kavramları nerede kullanıldı

| Kavram | Sınıf / dosya | Açıklama |
|---|---|---|
| Sınıf ve nesne | `Entities/Musteri.cs`, `Entities/Kiralama.cs` | Gerçek dünyadaki kavramlar veri ve davranışıyla birlikte sınıftır; kurucular geçersiz nesne oluşmasını engeller. |
| Kapsülleme | `Entities/Kiralama.cs`, `Entities/Dogrula.cs`, `Business/Guvenlik/Oturum.cs` | `Durum` ve tutarlar private set'tir, setter'lar değeri doğrular; oturumu yalnızca Business açabilir (`internal`). |
| Kalıtım | `Entities/Soyut/Ekipman.cs` → `SupBoard.cs`, `Kano.cs`, `CanYelegi.cs` | Ortak alanlar tek yerde durur, alt sınıflar yalnızca kendine özgü olanı ekler. |
| Çok biçimlilik | `Kiralama.Tamamla`, `Ekipman.UcretHesapla` | İade, ekipmanın türünü bilmeden `UcretHesapla` çağırır; her tür kendi kuralıyla hesaplar. |
| Soyut sınıf | `Entities/Soyut/BaseEntity.cs`, `Entities/Soyut/Ekipman.cs`, `Business/Servisler/Soyut/CrudServisiTemel.cs` | Tek başına nesnesi olmayan ortak yapı; alt sınıfı eksik üyeleri yazmaya zorlar. |
| Arayüz | `Business/Servisler/I*.cs`, `Business/Oneri/IAiOneriSaglayici.cs`, `UI/Altyapi/IKayitEkrani.cs` | Çağıran taraf sınıfı değil sözleşmeyi bilir; uygulama değiştirilebilir ve test edilebilir olur. |
| Generic | `DataAccess/Repository/IRepository.cs`, `ICrudServisi.cs`, `MusaitlikServisi.MusaitEkipmanlariGetir<T>` | Tek kod tüm entity'lerde tür güvenli çalışır; `where T : BaseEntity` kısıtı kullanılır. |
| Koleksiyonlar | `Business/Guvenlik/YetkiServisi.cs`, `Business/Servisler/MusaitlikServisi.cs`, `Entities/Kiralama.cs` | `Dictionary<Rol, HashSet<Islem>>` yetki matrisi, `HashSet<int>` dolu ekipmanlar, `ICollection` ilişkiler. |
| İstisna yönetimi | `Business/Istisnalar/`, `UI/Altyapi/HataYoneticisi.cs` | İş kuralı hataları soyut bir atadan türer; beklenmeyen hatalar tek yerde loglanır. |
| Katmanlı mimari | `src/` altındaki projeler | Her katmanın tek sorumluluğu vardır, referanslar tek yönlüdür. |
| Asenkron programlama | `UI/Ekranlar/OneriEkrani.cs`, `YapayZeka/ClaudeAiOneriSaglayici.cs`, `FormAcici.GetirAsync` | Yapay zeka isteği `async/await` ile arka planda çalışır, arayüz donmaz, istek iptal edilebilir. |
| Template Method | `Business/Servisler/Soyut/CrudServisiTemel.cs` | Ekle, Guncelle ve Sil adımları sabittir; alt servisler kanca metotlarını doldurur. |
| Strategy | `Business/Oneri/IAiOneriSaglayici.cs` ve uygulamaları | Öneri üretme yöntemi, `OneriServisi` değişmeden değiştirilebilir. |
| Decorator | `YapayZeka/YedekliOneriSaglayici.cs` | Aynı arayüzle başka bir sağlayıcıyı sarar, zaman aşımı ve yedeğe geçiş ekler. |
| Repository | `DataAccess/Repository/EfRepository.cs` | Veri erişimi tek sözleşmenin arkasındadır, servisler DbContext'i kullanmaz. |
| Dependency Injection | `UI/Program.cs` | Bağımlılıklar constructor'dan gelir; tüm bağlantılar tek yerde kurulur. |

`Entities/`, `Business/` gibi yollar `src/SuSporKiralama.` önekinin kısaltmasıdır.

## 7. Önemli tasarım kararları

**Veri modeli**
- **TPH:** Ekipman türleri tek tabloda durur. Türlerin çoğu alanı ortaktır, listeleme ve raporlar birleştirme (join) gerektirmez.
- **`UygulananBirimUcret`:** Ekipmanın fiyatı kiralama anında detaya kopyalanır; sonraki fiyat değişiklikleri eski kiralamaları etkilemez.
- **Restrict / Cascade:** Geçmişi ve mali kaydı olan veri silinmez; müşteri ve personel pasife alınır, ekipman Hizmet Dışı yapılır. Yalnızca ait olduğu kaydın parçası olan satırlar birlikte silinir.
- **Enum'lar metin olarak saklanır:** Veritabanında `Kirada` okumak 1'den anlaşılırdır.

**İş kuralları**
- **Durum makinesi entity'dedir:** Servis, örnek veri veya arayüz kuralı atlayamaz.
- **Önizlemeler Business'tadır:** `IadeOnizle` ve `IadeAl` aynı metodu çalıştırır, ekranda görünen tutar kaydedilenden farklı olamaz. Önizleme takip edilmeyen bir kopya üzerinde çalıştığı için hiçbir şey kaydetmez.
- **`TimeProvider`:** Servisler saati dışarıdan alır; gecikme, müsaitlik ve kilitlenme testleri beklemeden yazılır.
- **Aralıklar yarı açıktır:** `[başlangıç, bitiş)`. 14.00'te biten ve 14.00'te başlayan iki kiralama çakışmaz.
- **Önce kontrol, sonra tek `SaveChanges`:** Kural hatasında yarım kalmış değişiklik olmaz. Reddedilen güncelleme `Reload` ile geri alınır.
- **Gelir ödeme tarihine göredir:** Depozito ve depozitodan kesilen hasar gelire katılmaz.

**Güvenlik**
- **Şifre:** PBKDF2 (SHA-256, 100.000 yineleme, rastgele salt) ve sabit süreli karşılaştırma kullanılır. Art arda 5 hatalı denemede kullanıcı adı 5 dakika kilitlenir.
- **Yetki Business'ta denetlenir:** Arayüzün buton gizlemesi yalnızca kolaylıktır.
- **Yapay zeka çıktısına güvenilmez:** Önerilen kodlar müsait listeye göre süzülür, can yelekleri tamamlanır, ücret modelden alınmaz. Müşteri metni modele talimat değil veri olarak verilir.
- **Gizli bilgi loga girmez:** API anahtarı, bağlantı dizesi ve parolası log metninden silinir. SQL loglama parametre değerlerini yazmaz.

**Açılış**
- **Veritabanını uygulama kurar:** Kurulu bilgisayarda `dotnet ef` yoktur. `DataAccess/VeritabaniKurulumu` durumu okur (hazır, yok, migration bekliyor); `Program.cs` kullanıcıya sorar ve onaylanırsa `Database.Migrate()` çalışır. Örnek veri aynı `UseSeeding` yolundan gelir, bu yüzden sonuç `dotnet ef database update` ile aynıdır.
- **Loglar kullanıcı klasöründedir:** Program Files'a yazılamadığı için `%LocalAppData%\SuSporKiralama\logs` kullanılır.

**Arayüz**
- **Kalıtım yerine kompozisyon:** Designer generic veya soyut taban sınıftan türeyen ekranları açamaz; ortak davranış `EkranYardimcisi`'ndedir.
- **Kısa ömürlü DbContext:** Liste ekranları her işlemi kendi kapsamında yapar, eski veri göstermez.
- **Grid'e entity bağlanmaz:** Salt okunur satır record'ları kullanılır; örneğin personel satırında şifre özeti hiç yoktur.
- **Enum adları tek yerdedir:** Mesajlar ve ekranlar aynı Türkçe adları `GorunenAdlar`'dan alır.
- **Tek rapor, üç belge:** Rezervasyon, teslim ve iade belgelerinin ortak bölümleri bir kez tasarlanır.

Kararların aşama aşama gerekçeleri [PLAN.md](PLAN.md)'dedir.
