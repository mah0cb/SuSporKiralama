using Microsoft.EntityFrameworkCore;
using SuSporKiralama.Business.Guvenlik;
using SuSporKiralama.Business.Istisnalar;
using SuSporKiralama.DataAccess.Repository;
using SuSporKiralama.Entities;
using SuSporKiralama.Entities.Soyut;

namespace SuSporKiralama.Business.Servisler;

/// <summary>
/// Kiralama iş akışları. CrudServisiTemel'den türemez: temel sınıfın public Ekle/Guncelle/Sil
/// metotları kiralamanın serbestçe silinmesine veya durum kuralları atlanarak güncellenmesine
/// izin verirdi. Durum geçiş kuralları Kiralama entity'sinde, veritabanı gerektiren kurallar
/// (müsaitlik, müşteri/personel geçerliliği) burada.
///
/// Atomiklik: her metot önce tüm kontrolleri yapar, sonra nesneleri değiştirir ve tek bir
/// SaveChanges çağırır. Böylece kural hatasında bellekte de veritabanında da değişiklik kalmaz.
///
/// Değiştiren her işlem önce yetkiyi kontrol eder; kiralamayı yapan personel oturumdan alınır.
/// </summary>
public class KiralamaServisi(
    IRepository<Kiralama> kiralamaRepository,
    IRepository<Musteri> musteriRepository,
    IRepository<Personel> personelRepository,
    IRepository<Ekipman> ekipmanRepository,
    IMusaitlikServisi musaitlikServisi,
    IOturum oturum,
    IYetkiServisi yetki,
    TimeProvider zaman) : IKiralamaServisi
{
    // Kiralama ile birlikte yüklenen ilişkiler (iade ve ödeme hesabı bunlara ihtiyaç duyar).
    private static readonly string[] Iliskiler =
    [
        nameof(Kiralama.Musteri),
        $"{nameof(Kiralama.Detaylar)}.{nameof(KiralamaDetay.Ekipman)}",
        $"{nameof(Kiralama.Detaylar)}.{nameof(KiralamaDetay.HasarKayitlari)}",
        nameof(Kiralama.Odemeler)
    ];

    private DateTime Simdi => zaman.GetLocalNow().DateTime;

    public Kiralama IdIleGetir(int id) =>
        kiralamaRepository.Find(k => k.Id == id, Iliskiler).SingleOrDefault()
        ?? throw new KayitBulunamadiException("Kiralama", id);

    // --- Oluşturma ---

    public Kiralama RezervasyonOlustur(int musteriId, IEnumerable<int> ekipmanIdleri,
        DateTime baslangic, DateTime planlananBitis)
    {
        yetki.YetkiKontrol(Islem.KiralamaIslemleri);
        if (baslangic <= Simdi)
            throw new DogrulamaException("Rezervasyonun başlangıç zamanı gelecekte olmalıdır.");

        var kiralama = YeniKiralama(musteriId, ekipmanIdleri, baslangic, planlananBitis);
        kiralamaRepository.Add(kiralama);
        kiralamaRepository.SaveChanges();
        return kiralama;
    }

    public Kiralama KiralamaBaslat(int musteriId, IEnumerable<int> ekipmanIdleri, DateTime planlananBitis)
    {
        yetki.YetkiKontrol(Islem.KiralamaIslemleri);
        var simdi = Simdi;
        var kiralama = YeniKiralama(musteriId, ekipmanIdleri, simdi, planlananBitis);
        KuralIle(() => kiralama.TeslimEt(simdi)); // kapıdan kiralama = oluştur + hemen teslim et

        kiralamaRepository.Add(kiralama);
        kiralamaRepository.SaveChanges();
        return kiralama;
    }

    // --- Durum geçişleri ---

    public void TeslimEt(int kiralamaId)
    {
        yetki.YetkiKontrol(Islem.KiralamaIslemleri);
        var kiralama = IdIleGetir(kiralamaId);
        var simdi = Simdi;

        // Rezervasyondan bu yana ekipman bakıma alınmış veya gecikmiş bir kiralama yüzünden
        // hâlâ dışarıda olabilir. Teslim mümkün değilse (durum/süre) hatayı entity verir.
        if (kiralama.Durum == KiralamaDurumu.Rezerve && simdi < kiralama.PlanlananBitisZamani)
            MusaitlikKontrol(kiralama.Detaylar.Select(d => d.Ekipman), simdi, kiralama.PlanlananBitisZamani, kiralama.Id);

        KuralIle(() => kiralama.TeslimEt(simdi));
        kiralamaRepository.SaveChanges();
    }

    public void IadeAl(int kiralamaId, IEnumerable<HasarBilgisi>? hasarlar = null)
    {
        yetki.YetkiKontrol(Islem.KiralamaIslemleri);
        IadeyiUygula(IdIleGetir(kiralamaId), hasarlar, Simdi);
        kiralamaRepository.SaveChanges();
    }

    /// <summary>
    /// İadenin tüm kontrolleri ve hesabı. IadeAl ve IadeOnizle ortak kullanır; böylece önizlemede
    /// görünen tutar ile kaydedilen tutar farklı hesaplanamaz. Kaydetme çağıranın işidir.
    /// </summary>
    private static void IadeyiUygula(Kiralama kiralama, IEnumerable<HasarBilgisi>? hasarlar, DateTime simdi)
    {
        // Hasarlar detaylara eklenmeden önce kontrol edilir; aksi halde hata durumunda eklenen
        // hasar kayıtları bellekte kalırdı.
        if (kiralama.Durum != KiralamaDurumu.Aktif)
            throw new IslemYapilamazException($"{GorunenAdlar.Ad(kiralama.Durum)} durumundaki kiralamanın iadesi alınamaz.");

        var eklenecekler = new List<(KiralamaDetay Detay, HasarKaydi Hasar)>();
        foreach (var bilgi in hasarlar ?? [])
        {
            var detay = kiralama.Detaylar.FirstOrDefault(d => d.Id == bilgi.KiralamaDetayId)
                ?? throw new DogrulamaException($"Hasar bildirilen satır (Id: {bilgi.KiralamaDetayId}) bu kiralamaya ait değil.");

            HasarKaydi hasar = null!;
            KuralIle(() => hasar = new HasarKaydi(detay.Id, bilgi.Aciklama, bilgi.Bedel) { KayitTarihi = simdi });
            eklenecekler.Add((detay, hasar));
        }

        // Saat geri alınmışsa (ör. yaz saati bitişi) iade anı teslimden önce görünebilir; Tamamla bunu
        // reddederdi ama o noktada hasarlar eklenmiş olurdu. Bu yüzden burada, önceden kontrol edilir.
        if (simdi < kiralama.BaslangicZamani)
            throw new IslemYapilamazException("İade zamanı teslim zamanından önce olamaz; bilgisayarın saatini kontrol edin.");

        foreach (var (detay, hasar) in eklenecekler)
            detay.HasarKayitlari.Add(hasar);
        KuralIle(() => kiralama.Tamamla(simdi)); // ücret, depozito mahsubu ve ekipman durumları
    }

    public void IptalEt(int kiralamaId)
    {
        yetki.YetkiKontrol(Islem.KiralamaIslemleri);
        var kiralama = IdIleGetir(kiralamaId);
        KuralIle(kiralama.IptalEt);
        kiralamaRepository.SaveChanges();
    }

    // --- Ödeme ---

    public Odeme OdemeEkle(int kiralamaId, decimal tutar, OdemeTipi odemeTipi, string? aciklama = null)
    {
        yetki.YetkiKontrol(Islem.OdemeAlma);
        var kiralama = IdIleGetir(kiralamaId);

        // Tutar iade anında kesinleşir; öncesinde fazla ödemenin sınırı belli olmaz.
        if (kiralama.Durum != KiralamaDurumu.Tamamlandi)
            throw new IslemYapilamazException("Ödeme yalnızca iadesi alınmış (tamamlanmış) kiralamaya eklenebilir.");

        Odeme odeme = null!;
        KuralIle(() => odeme = new Odeme(kiralama.Id, tutar, odemeTipi, Simdi) { Aciklama = aciklama });

        if (tutar > kiralama.KalanBorc)
            throw new IslemYapilamazException(
                $"Ödeme tutarı ({tutar:N2} TL) kalan borcu ({kiralama.KalanBorc:N2} TL) aşamaz.");

        kiralama.Odemeler.Add(odeme);
        kiralamaRepository.SaveChanges();
        return odeme;
    }

    // --- Önizlemeler (kayıt yapmaz) ---

    public KiralamaOnizlemesi KiralamaOnizle(IEnumerable<int> ekipmanIdleri, DateTime? baslangic, DateTime planlananBitis)
    {
        var sure = planlananBitis - (baslangic ?? Simdi);
        if (sure <= TimeSpan.Zero)
            throw new DogrulamaException("Planlanan bitiş zamanı başlangıç zamanından sonra olmalıdır.");

        // Kiralama anında ekipmanın güncel fiyatı kopyalanır; önizleme de güncel fiyatla hesaplanır.
        var idler = ekipmanIdleri.ToList();
        var ekipmanlar = ekipmanRepository.Query().Where(e => idler.Contains(e.Id)).ToList();
        return new KiralamaOnizlemesi(
            ekipmanlar.Sum(e => e.UcretHesapla(sure)),
            ekipmanlar.Sum(e => e.DepozitoTutari),
            ekipmanlar.Sum(e => e.TasidigiKisiSayisi),
            ekipmanlar.Count(e => e is CanYelegi));
    }

    public IadeOnizlemesi IadeOnizle(int kiralamaId, IEnumerable<HasarBilgisi>? hasarlar = null)
    {
        // Takip edilmeyen (AsNoTracking) kopya üzerinde gerçek iade hesabı çalıştırılır. Kopyayı DbContext
        // bilmediği için sonraki bir SaveChanges bu değişiklikleri veritabanına yazamaz.
        var kopya = Iliskiler.Aggregate(kiralamaRepository.Query(), (sorgu, yol) => sorgu.Include(yol))
            .SingleOrDefault(k => k.Id == kiralamaId)
            ?? throw new KayitBulunamadiException("Kiralama", kiralamaId);
        var simdi = Simdi;
        IadeyiUygula(kopya, hasarlar, simdi);

        return new IadeOnizlemesi(
            kopya.BaslangicZamani,
            simdi,
            kopya.GecikmeSuresi(simdi),
            kopya.Detaylar.Sum(d => d.HesaplananUcret!.Value),
            kopya.HasarBedeliToplami,
            kopya.DepozitoTutari,
            kopya.DepozitoMahsupTutari,
            kopya.IadeEdilenDepozito,
            kopya.KalanBorc,
            kopya.Detaylar.Select(d => new IadeOnizlemeSatiri(d.Id, d.HesaplananUcret!.Value, d.Ekipman.Durum)).ToList());
    }

    // --- Sorgular ---

    public List<Kiralama> AktifKiralamalar() =>
        kiralamaRepository.Find(k => k.Durum == KiralamaDurumu.Aktif, Iliskiler)
            .OrderBy(k => k.PlanlananBitisZamani)
            .ToList();

    public List<Kiralama> GecikmisKiralamalar()
    {
        var simdi = Simdi;
        return kiralamaRepository.Find(k => k.Durum == KiralamaDurumu.Aktif && k.PlanlananBitisZamani < simdi, Iliskiler)
            .OrderBy(k => k.PlanlananBitisZamani)
            .ToList();
    }

    public List<Kiralama> MusteriGecmisi(int musteriId) =>
        kiralamaRepository.Find(k => k.MusteriId == musteriId, Iliskiler)
            .OrderByDescending(k => k.BaslangicZamani)
            .ToList();

    public List<Kiralama> BugunkuRezervasyonlar()
    {
        var bugun = Simdi.Date;
        var yarin = bugun.AddDays(1);
        return kiralamaRepository.Find(k => k.Durum == KiralamaDurumu.Rezerve
                                            && k.BaslangicZamani >= bugun && k.BaslangicZamani < yarin, Iliskiler)
            .OrderBy(k => k.BaslangicZamani)
            .ToList();
    }

    public List<Kiralama> RezerveKiralamalar() =>
        kiralamaRepository.Find(k => k.Durum == KiralamaDurumu.Rezerve, Iliskiler)
            .OrderBy(k => k.BaslangicZamani)
            .ToList();

    public List<Kiralama> TamamlananKiralamalar(DateOnly baslangic, DateOnly bitis)
    {
        if (bitis < baslangic)
            throw new DogrulamaException("Bitiş tarihi başlangıç tarihinden önce olamaz.");

        var ilk = baslangic.ToDateTime(TimeOnly.MinValue);
        var son = bitis.AddDays(1).ToDateTime(TimeOnly.MinValue); // bitiş gününün tamamı dahil
        return kiralamaRepository.Find(k => k.Durum == KiralamaDurumu.Tamamlandi
                                            && k.GercekBitisZamani >= ilk && k.GercekBitisZamani < son, Iliskiler)
            .OrderByDescending(k => k.GercekBitisZamani)
            .ToList();
    }

    public List<Kiralama> BugunOdemeAlinanlar()
    {
        var bugun = Simdi.Date;
        var yarin = bugun.AddDays(1);
        return kiralamaRepository.Find(k => k.Odemeler.Any(o => o.OdemeTarihi >= bugun && o.OdemeTarihi < yarin), Iliskiler)
            .OrderByDescending(k => k.BaslangicZamani)
            .ToList();
    }

    public List<Kiralama> TumKiralamalar() =>
        kiralamaRepository.Find(_ => true, Iliskiler)
            .OrderByDescending(k => k.BaslangicZamani)
            .ToList();

    // --- Yardımcılar ---

    /// <summary>Tüm kontrollerden geçmiş, henüz context'e eklenmemiş Rezerve kiralama oluşturur.</summary>
    private Kiralama YeniKiralama(int musteriId, IEnumerable<int> ekipmanIdleri,
        DateTime baslangic, DateTime planlananBitis)
    {
        if (planlananBitis <= baslangic)
            throw new DogrulamaException("Planlanan bitiş zamanı başlangıç zamanından sonra olmalıdır.");

        var musteri = musteriRepository.GetById(musteriId) ?? throw new KayitBulunamadiException("Müşteri", musteriId);
        if (!musteri.AktifMi)
            throw new IslemYapilamazException($"{musteri.AdSoyad} pasif bir müşteri olduğu için kiralama yapılamaz.");

        // Oturum açıkken personel pasife alınmış veya silinmiş olabilir; kayıt yeniden kontrol edilir.
        var personelId = oturum.PersonelId;
        var personel = personelRepository.GetById(personelId) ?? throw new KayitBulunamadiException("Personel", personelId);
        if (!personel.AktifMi)
            throw new IslemYapilamazException($"{personel.AdSoyad} pasif bir personel olduğu için kiralama yapamaz.");

        var idler = ekipmanIdleri.ToList();
        if (idler.Count == 0)
            throw new DogrulamaException("Kiralama için en az bir ekipman seçilmelidir.");
        if (idler.Distinct().Count() != idler.Count)
            throw new DogrulamaException("Aynı ekipman bir kiralamaya iki kez eklenemez.");

        var ekipmanlar = idler
            .Select(id => ekipmanRepository.GetById(id) ?? throw new KayitBulunamadiException("Ekipman", id))
            .ToList();
        MusaitlikKontrol(ekipmanlar, baslangic, planlananBitis, haricKiralamaId: null);

        var kiralama = new Kiralama(musteriId, personelId, baslangic, planlananBitis) { OlusturmaTarihi = Simdi };
        foreach (var ekipman in ekipmanlar)
            kiralama.Detaylar.Add(new KiralamaDetay(ekipman)); // o anki fiyat kopyalanır
        return kiralama;
    }

    // NOT: ekipman başına bir sorgu; kiralamada birkaç ekipman olduğu için yeterli.
    private void MusaitlikKontrol(IEnumerable<Ekipman> ekipmanlar, DateTime baslangic, DateTime bitis, int? haricKiralamaId)
    {
        var musaitOlmayanlar = ekipmanlar
            .Where(e => !musaitlikServisi.MusaitMi(e.Id, baslangic, bitis, haricKiralamaId))
            .Select(e => e.Kod)
            .ToList();

        if (musaitOlmayanlar.Count > 0)
            throw new IslemYapilamazException(
                $"Şu ekipmanlar istenen zaman aralığında müsait değil: {string.Join(", ", musaitOlmayanlar)}.");
    }

    /// <summary>
    /// Entity kurallarını iş kuralı exception'larına çevirir: geçersiz değer (ArgumentException)
    /// → DogrulamaException, geçersiz durum geçişi (InvalidOperationException) → IslemYapilamazException.
    /// </summary>
    private static void KuralIle(Action islem)
    {
        try
        {
            islem();
        }
        catch (ArgumentException ex)
        {
            throw new DogrulamaException(ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new IslemYapilamazException(ex.Message, ex);
        }
    }
}
