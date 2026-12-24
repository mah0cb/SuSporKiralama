using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using SuSporKiralama.Business.Oneri;
using SuSporKiralama.Entities;
using SuSporKiralama.Entities.Soyut;

namespace SuSporKiralama.UI.Altyapi;

/// <summary>
/// Enum değerlerinin ve ekipman türlerinin kullanıcıya gösterilen Türkçe adları.
/// Kod içindeki adlar (ör. HizmetDisi) yalnızca burada okunabilir metne (Hizmet Dışı) çevrilir.
/// </summary>
public static class Metinler
{
    public static string Ad(Enum deger) => deger switch
    {
        EkipmanDurumu.Musait => "Müsait",
        EkipmanDurumu.Kirada => "Kirada",
        EkipmanDurumu.Bakimda => "Bakımda",
        EkipmanDurumu.HizmetDisi => "Hizmet Dışı",
        DeneyimSeviyesi.Baslangic => "Başlangıç",
        DeneyimSeviyesi.Orta => "Orta",
        DeneyimSeviyesi.Ileri => "İleri",
        Rol.Admin => "Yönetici",
        Rol.Personel => "Personel",
        SupBoardTipi.Sisme => "Şişme",
        SupBoardTipi.Sert => "Sert",
        KiralamaDurumu.Rezerve => "Rezerve",
        KiralamaDurumu.Aktif => "Aktif",
        KiralamaDurumu.Tamamlandi => "Tamamlandı",
        KiralamaDurumu.IptalEdildi => "İptal Edildi",
        DepozitoDurumu.Alinmadi => "Alınmadı",
        DepozitoDurumu.Alindi => "Alındı",
        DepozitoDurumu.IadeEdildi => "İade Edildi",
        DepozitoDurumu.KismenIadeEdildi => "Kısmen İade Edildi",
        DepozitoDurumu.MahsupEdildi => "Mahsup Edildi",
        OdemeTipi.Nakit => "Nakit",
        OdemeTipi.KrediKarti => "Kredi Kartı",
        OdemeTipi.Havale => "Havale",
        _ => deger.ToString() // ör. beden: S, M, L, XL
    };

    /// <summary>Kiralamanın o anki durumunda basılan belgenin adı.</summary>
    public static string FisBasligi(KiralamaDurumu durum) => durum switch
    {
        KiralamaDurumu.Rezerve => "Rezervasyon Belgesi",
        KiralamaDurumu.Aktif => "Teslim Fişi",
        _ => "İade Fişi"
    };

    /// <summary>Süre dakikaya kadar okunur biçimde, ör. "1 gün 2 sa 15 dk"; sıfırsa "0 dk".</summary>
    public static string Sure(TimeSpan sure)
    {
        var metin = "";
        if (sure.Days > 0) metin += $"{sure.Days} gün ";
        if (sure.Hours > 0) metin += $"{sure.Hours} sa ";
        if (sure.Minutes > 0) metin += $"{sure.Minutes} dk";
        return metin.Length > 0 ? metin.TrimEnd() : "0 dk";
    }

    public static string TurAdi(Ekipman ekipman) => TurAdi(ekipman.GetType().Name);

    /// <summary>Raporlardaki tür adı (sınıf adıyla aynı) için görünen ad.</summary>
    public static string TurAdi(string tur) => tur switch
    {
        nameof(SupBoard) => "SUP Board",
        nameof(Kano) => "Kano",
        nameof(CanYelegi) => "Can Yeleği",
        _ => tur
    };

    /// <summary>Türe özel bilgiler tek satırda, ör. "320 cm · 120 kg · Şişme".</summary>
    public static string Ozellikler(Ekipman ekipman) => Ozellikler(EkipmanOzeti.Olustur(ekipman));

    /// <summary>Öneri sonucundaki ekipman için aynı metin; öneride entity değil özeti gelir.</summary>
    public static string Ozellikler(EkipmanOzeti ozet) => ozet switch
    {
        { SupTipi: { } tip } => $"{ozet.UzunlukCm} cm · {ozet.MaxTasimaKg} kg · {Ad(tip)}",
        { KisiKapasitesi: { } kisi } => $"{kisi} kişilik",
        { Beden: { } beden } => $"Beden {beden}",
        _ => ""
    };

    /// <summary>Açılır listeyi enum değerleriyle doldurur: görünen metin Türkçe ad, değer enum'un kendisi.</summary>
    public static void Doldur<T>(ImageComboBoxEdit liste, params T[] haric) where T : struct, Enum
    {
        foreach (var deger in Enum.GetValues<T>())
            if (Array.IndexOf(haric, deger) < 0)
                liste.Properties.Items.Add(new ImageComboBoxItem(Ad(deger), deger));
    }
}
