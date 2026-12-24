namespace SuSporKiralama.Business.Raporlar;

/// <summary>
/// İşletmeye özgü ayarlar; doluluk oranı "açık olunan saat" üzerinden hesaplandığı, kiralama fişinde de
/// işletme bilgileri yazdığı için gerekir. Koda gömülmez: UI appsettings.json'dan okuyup servislere verir.
/// </summary>
public record IsletmeAyarlari(TimeOnly AcilisSaati, TimeOnly KapanisSaati)
{
    public static IsletmeAyarlari Varsayilan { get; } = new(new TimeOnly(9, 0), new TimeOnly(19, 0));

    // Fişin başlığında yazar. Adres ve telefon tanımlı değilse fişte boş kalır.
    public string Ad { get; init; } = "Su Sporları Kiralama";
    public string Adres { get; init; } = "";
    public string Telefon { get; init; } = "";

    public TimeSpan GunlukAcikSure => KapanisSaati - AcilisSaati;
}
