using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace SuSporKiralama.DataAccess;

public enum VeritabaniDurumu
{
    Hazir,
    Yok,
    MigrationBekliyor
}

/// <summary>
/// Açılışta veritabanının durumunu okur ve gerekirse oluşturur. Kurulu bilgisayarda "dotnet ef"
/// komutu bulunmadığı için aynı işi uygulamanın kendisi yapar.
/// </summary>
public static class VeritabaniKurulumu
{
    private const int VeritabaniYokHatasi = 4060; // SQL Server: "Cannot open database ... requested by the login"

    /// <summary>
    /// CanConnect yerine bağlantı gerçekten açılır: CanConnect hatayı yutar. Sunucuya ulaşılamıyorsa
    /// asıl hata çağırana gider.
    /// </summary>
    public static VeritabaniDurumu DurumuOku(SuSporKiralamaDbContext context)
    {
        try
        {
            context.Database.OpenConnection();
        }
        catch (Exception hata) when (SqlHatasi(hata)?.Number == VeritabaniYokHatasi)
        {
            return VeritabaniDurumu.Yok;
        }

        try
        {
            return context.Database.GetPendingMigrations().Any()
                ? VeritabaniDurumu.MigrationBekliyor
                : VeritabaniDurumu.Hazir;
        }
        finally
        {
            context.Database.CloseConnection();
        }
    }

    /// <summary>
    /// Veritabanı yoksa oluşturur, bekleyen migration'ları uygular. "dotnet ef database update" gibi
    /// ardından UseSeeding çalışır: boş veritabanına o ana göre kurulan örnek veri yüklenir.
    /// </summary>
    public static void Uygula(SuSporKiralamaDbContext context) => context.Database.Migrate();

    /// <summary>EF bazı bağlantı hatalarını InvalidOperationException içine sarar; asıl hata içindedir.</summary>
    public static SqlException? SqlHatasi(Exception hata) => hata as SqlException ?? hata.InnerException as SqlException;
}
