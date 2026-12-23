using SuSporKiralama.Entities;

namespace SuSporKiralama.Business.Servisler;

/// <summary>
/// Kiralama yalnızca bu iş akışlarıyla değişir; genel Ekle/Guncelle/Sil yoktur.
/// Her işlem tek SaveChanges ile kaydedilir; kural hatasında hiçbir değişiklik kalmaz.
/// Değiştiren işlemler yetki ister (KiralamaIslemleri / OdemeAlma); kiralamayı yapan personel
/// oturumdaki personeldir.
/// </summary>
public interface IKiralamaServisi
{
    /// <summary>Müşteri, detaylar (ekipman ve hasarlarıyla) ve ödemelerle birlikte getirir.</summary>
    Kiralama IdIleGetir(int id);

    /// <summary>İleri tarihli rezervasyon (Rezerve). Başlangıç gelecekte olmalı, ekipmanlar müsait olmalı.</summary>
    Kiralama RezervasyonOlustur(int musteriId, IEnumerable<int> ekipmanIdleri,
        DateTime baslangic, DateTime planlananBitis);

    /// <summary>Kapıdan gelen müşteri: başlangıç şimdi, kiralama doğrudan Aktif olur.</summary>
    Kiralama KiralamaBaslat(int musteriId, IEnumerable<int> ekipmanIdleri, DateTime planlananBitis);

    /// <summary>Rezervasyonu Aktif yapar; başlangıç gerçek teslim anı olur, müsaitlik yeniden kontrol edilir.</summary>
    void TeslimEt(int kiralamaId);

    /// <summary>İade: ücret gerçek süreden hesaplanır, hasar bedeli depozitodan mahsup edilir.</summary>
    void IadeAl(int kiralamaId, IEnumerable<HasarBilgisi>? hasarlar = null);

    /// <summary>Sadece Rezerve kiralamalar iptal edilebilir.</summary>
    void IptalEt(int kiralamaId);

    /// <summary>
    /// Tamamlanmış kiralamaya ödeme ekler. Tutar pozitif olmalı ve kalan borcu (Kiralama.KalanBorc) aşamaz.
    /// </summary>
    Odeme OdemeEkle(int kiralamaId, decimal tutar, OdemeTipi odemeTipi, string? aciklama = null);

    /// <summary>
    /// Seçilen ekipmanların tahmini ücreti ve depozitosu; hiçbir şey kaydedilmez. baslangic null ise
    /// kapıdan kiralama gibi şimdi başlar. Ekipman seçilmemişse tutarlar 0 döner.
    /// </summary>
    KiralamaOnizlemesi KiralamaOnizle(IEnumerable<int> ekipmanIdleri, DateTime? baslangic, DateTime planlananBitis);

    /// <summary>
    /// İade şimdi alınsa ne olacağını IadeAl ile aynı hesapla döner; hiçbir şey kaydedilmez.
    /// </summary>
    IadeOnizlemesi IadeOnizle(int kiralamaId, IEnumerable<HasarBilgisi>? hasarlar = null);

    List<Kiralama> AktifKiralamalar();

    /// <summary>Aktif olup planlanan bitişi geçmiş kiralamalar.</summary>
    List<Kiralama> GecikmisKiralamalar();

    /// <summary>Müşterinin tüm kiralamaları, en yeniden eskiye.</summary>
    List<Kiralama> MusteriGecmisi(int musteriId);

    List<Kiralama> BugunkuRezervasyonlar();

    /// <summary>Teslim edilmeyi bekleyen tüm rezervasyonlar, en yakın başlangıçtan itibaren.</summary>
    List<Kiralama> RezerveKiralamalar();

    /// <summary>İadesi [baslangic, bitis] günlerinde (iki uç dahil) alınanlar, en yeniden eskiye.</summary>
    List<Kiralama> TamamlananKiralamalar(DateOnly baslangic, DateOnly bitis);

    /// <summary>Bugün en az bir ödemesi alınan kiralamalar (bugünkü gelirin kaynağı), en yeniden eskiye.</summary>
    List<Kiralama> BugunOdemeAlinanlar();

    /// <summary>İptaller dahil tüm kiralamalar, en yeniden eskiye.</summary>
    List<Kiralama> TumKiralamalar();
}
