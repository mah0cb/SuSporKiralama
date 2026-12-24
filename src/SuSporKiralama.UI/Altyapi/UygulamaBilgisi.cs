namespace SuSporKiralama.UI.Altyapi;

/// <summary>
/// Açılışta ayarlardan okunan, ekranda gösterilen bilgiler (durum çubuğu, öneri ekranı). Formlar
/// DbContext'e ve API anahtarına erişmesin diye ayrı bir nesne olarak verilir: anahtarın kendisi
/// burada yoktur, yalnızca tanımlı olup olmadığı vardır.
/// </summary>
public record UygulamaBilgisi(string VeritabaniAdi, bool YapayZekaAnahtariVar, string YapayZekaModeli);
