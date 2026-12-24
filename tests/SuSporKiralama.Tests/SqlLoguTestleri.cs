using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SuSporKiralama.DataAccess;

namespace SuSporKiralama.Tests;

public class SqlLoguTestleri
{
    [Fact]
    public void SqlLogla_SqlMetniniYazar_ParametreDegeriniYazmaz()
    {
        using var baglanti = new SqliteConnection("DataSource=:memory:");
        baglanti.Open();
        var log = new List<string>();
        var secenekler = new DbContextOptionsBuilder<SuSporKiralamaDbContext>();
        secenekler.UseSqlite(baglanti).SqlLogla(log.Add);
        using var context = new SuSporKiralamaDbContext(secenekler.Options);
        context.Database.ExecuteSqlRaw("CREATE TABLE Musteriler (Id INTEGER, Telefon TEXT)");
        log.Clear();

        var telefon = "05321112233";
        context.Musteriler.Where(m => m.Telefon == telefon).Select(m => m.Id).ToList();

        var sql = Assert.Single(log);
        Assert.Contains("SELECT", sql);
        Assert.Contains("@telefon", sql);
        Assert.DoesNotContain(telefon, sql);
    }
}
