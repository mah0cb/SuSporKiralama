namespace SuSporKiralama.UI.Altyapi;

/// <summary>Ana formdaki "Kayıt İşlemleri" Ribbon sayfasındaki butonlar.</summary>
public enum KayitIslemi
{
    Ekle, Duzenle, Sil, Yenile, ExcelAktar,
    FiyatGuncelle, DurumDegistir,       // Ekipman ekranı
    SifreDegistir, AktiflikDegistir,    // Personel ekranı
    YeniKiralama, Rezervasyon, TeslimEt, IadeAl, OdemeAl, IptalEt, Fis, // Kiralamalar ekranı
    GrafikAktar, PdfAktar               // Dashboard
}

/// <summary>
/// Kayıt listesi ekranlarının (Ekipman, Müşteri, Personel, Kiralama) ana formla sözleşmesi. Ana form hangi ekranın
/// açık olduğunu bilmeden butonları bu arayüz üzerinden gösterir/gizler ve tıklamayı ekrana iletir.
/// </summary>
public interface IKayitEkrani
{
    /// <summary>Buton bu ekranda var mı ve oturumdaki personelin yetkisi yetiyor mu?</summary>
    bool IslemGorunur(KayitIslemi islem);

    /// <summary>
    /// Buton şu an tıklanabilir mi? Yalnızca butonları seçili kayda göre değişen ekranlar uygular;
    /// diğerlerinde görünen her buton etkindir (arayüzün varsayılan gövdesi).
    /// </summary>
    bool IslemEtkin(KayitIslemi islem) => true;

    /// <summary>Seçili kayıt değişti, butonların etkinliği yeniden sorulmalı. Varsayılanı boştur.</summary>
    event EventHandler? IslemlerDegisti { add { } remove { } }

    /// <summary>Ekranın sekmesi öne geldi. Başka ekrandaki işlemlerden etkilenen ekranlar burada yenilenir.</summary>
    void EkranaDonuldu() { }

    void Calistir(KayitIslemi islem);
}
