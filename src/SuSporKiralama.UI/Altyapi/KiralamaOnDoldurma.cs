namespace SuSporKiralama.UI.Altyapi;

public enum KiralamaModu { YeniKiralama, Rezervasyon }

/// <summary>
/// Kiralama formunu dolu açmak için isteğe bağlı değerler; null olan alan formun varsayılanıyla açılır.
/// Öneri ekranı, önerdiği ekipmanları ve aralığı bununla forma aktarır. Aralıkta müsait
/// olmayan ekipman varsa form bunu bildirip seçime almaz.
/// </summary>
public sealed record KiralamaOnDoldurma(
    IReadOnlyCollection<int> EkipmanIdleri,
    int? MusteriId = null,
    DateTime? Baslangic = null,
    DateTime? PlanlananBitis = null);
