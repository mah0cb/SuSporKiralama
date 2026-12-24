using SuSporKiralama.Entities;

namespace SuSporKiralama.Business;

/// <summary>
/// Enum değerlerinin kullanıcıya gösterilen Türkçe adları; dönüşüm yalnızca burada yapılır.
/// Hem iş kuralı mesajları hem arayüz (UI'daki Metinler üzerinden) aynı adları kullanır.
/// </summary>
public static class GorunenAdlar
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
        Beden => deger.ToString(), // S, M, L, XL
        _ => throw new ArgumentOutOfRangeException(nameof(deger), $"Görünen adı tanımlı değil: {deger.GetType().Name}.{deger}")
    };
}
