using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace SuSporKiralama.DataAccess;

/// <summary>EF Core'un ürettiği SQL'i izlemek için (sunum ve geliştirme); appsettings.json'dan açılır.</summary>
public static class SqlLogu
{
    /// <summary>
    /// Çalıştırılan her komutun yalnızca SQL metnini verir. Parametreler (@p0, @ad...) metinde adlarıyla
    /// kalır, değerleri hiç okunmaz: telefon veya şifre özeti gibi veriler çıktıya girmez.
    /// </summary>
    public static DbContextOptionsBuilder SqlLogla(this DbContextOptionsBuilder secenekler, Action<string> yaz) =>
        secenekler.LogTo(
            (olay, _) => olay == RelationalEventId.CommandExecuting,
            olay => yaz(((CommandEventData)olay).Command.CommandText + Environment.NewLine));
}
