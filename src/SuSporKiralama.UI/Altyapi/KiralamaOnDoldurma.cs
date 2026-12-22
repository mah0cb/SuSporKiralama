namespace SuSporKiralama.UI.Altyapi;

public enum KiralamaModu { YeniKiralama, Rezervasyon }

/// <summary>
/// Kiralama formunu dolu açmak için isteğe bağlı değerler; null olan alan formun varsayılanıyla açılır.
/// 9. aşamadaki öneri ekranı, önerdiği ekipmanları ve aralığı bununla forma aktaracak. Aralıkta müsait
/// olmayan ekipman varsa form bunu bildirip seçime almaz.
/// </summary>
public sealed record KiralamaOnDoldurma(
    IReadOnlyCollection<int> EkipmanIdleri,
    int? MusteriId = null,
    DateTime? Baslangic = null,
    DateTime? PlanlananBitis = null);
