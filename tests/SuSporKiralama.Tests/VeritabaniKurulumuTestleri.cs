using Microsoft.EntityFrameworkCore;
using SuSporKiralama.DataAccess;

namespace SuSporKiralama.Tests;

public class VeritabaniKurulumuTestleri
{
    [Fact]
    public void DurumuOku_MigrationUygulanmamissa_MigrationBekliyor()
    {
        // TestVeritabani şemayı migration'sız kurar; migration geçmişi boştur.
        using var db = new TestVeritabani();

        Assert.Equal(VeritabaniDurumu.MigrationBekliyor, VeritabaniKurulumu.DurumuOku(db.Context));
    }

    [Fact]
    public void DurumuOku_TumMigrationlarUygulanmissa_Hazir()
    {
        using var db = new TestVeritabani();
        // Migration'lar SQL Server'a özel olduğu için SQLite'ta çalıştırılmaz, geçmişe uygulanmış yazılır.
        db.Context.Database.ExecuteSqlRaw(
            "CREATE TABLE __EFMigrationsHistory (MigrationId TEXT PRIMARY KEY, ProductVersion TEXT NOT NULL)");
        foreach (var migration in db.Context.Database.GetMigrations())
            db.Context.Database.ExecuteSql($"INSERT INTO __EFMigrationsHistory VALUES ({migration}, '10')");

        Assert.Equal(VeritabaniDurumu.Hazir, VeritabaniKurulumu.DurumuOku(db.Context));
    }

    // Model değişip migration eklenmezse Migrate() hata verir ve kurulu uygulama veritabanını oluşturamaz.
    // Yalnızca model karşılaştırılır, sunucuya bağlanılmaz.
    [Fact]
    public void Migrationlar_ModelleGunceldir()
    {
        using var context = new SuSporKiralamaDbContext(
            new DbContextOptionsBuilder<SuSporKiralamaDbContext>().UseSqlServer("Server=yok").Options);

        Assert.False(context.Database.HasPendingModelChanges());
    }
}
