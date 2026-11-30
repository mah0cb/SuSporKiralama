<#
.SYNOPSIS
    Demo veritabanını sıfırlar: siler, migration'larla yeniden oluşturur ve örnek veriyi yükler.

.DESCRIPTION
    Örnek veri çalıştığı ana göre kurulur (gecikmiş kiralama, bugünkü rezervasyon, son 30 günün
    gelirleri). Sunumdan hemen önce çalıştırılırsa dashboard güncel ve dolu görünür.
    Proje kök dizininden de scripts klasöründen de çalıştırılabilir.

.PARAMETER Onayla
    Onay sorusunu atlar.

.EXAMPLE
    .\scripts\demo-sifirla.ps1
    .\scripts\demo-sifirla.ps1 -Onayla
#>
param([switch]$Onayla)

$ErrorActionPreference = 'Stop'

function Durdur([string]$mesaj) {
    Write-Host ""
    Write-Host "HATA: $mesaj" -ForegroundColor Red
    exit 1
}

# Tek değer döndüren SQL sorgusu.
function Sorgula([System.Data.SqlClient.SqlConnection]$baglanti, [string]$sql) {
    $komut = $baglanti.CreateCommand()
    $komut.CommandText = $sql
    return $komut.ExecuteScalar()
}

# Betik nereden çalıştırılırsa çalıştırılsın göreli yollar proje kökünden çözülür.
$kok = Split-Path $PSScriptRoot -Parent
Push-Location $kok
try {
    $dataAccess = 'src/SuSporKiralama.DataAccess'

    # Bağlantı dizesi "dotnet ef" komutlarının kullandığı dosyadan okunur (repoda yoktur).
    $ayarDosyasi = Join-Path $dataAccess 'appsettings.json'
    if (-not (Test-Path $ayarDosyasi)) {
        Durdur "$ayarDosyasi bulunamadı. Önce şu komutu çalıştırın:`n  Copy-Item $dataAccess/appsettings.example.json $ayarDosyasi"
    }
    $baglantiDizesi = (Get-Content $ayarDosyasi -Raw -Encoding UTF8 | ConvertFrom-Json).ConnectionStrings.SuSporKiralama
    if (-not $baglantiDizesi) { Durdur "$ayarDosyasi içinde 'ConnectionStrings:SuSporKiralama' tanımlı değil." }

    $ayar = New-Object System.Data.SqlClient.SqlConnectionStringBuilder $baglantiDizesi
    $veritabani = $ayar.InitialCatalog

    Write-Host ""
    Write-Host "UYARI: Bu işlem veritabanındaki tüm verileri siler." -ForegroundColor Red
    Write-Host "Veritabanı: $veritabani ($($ayar.DataSource))"
    Write-Host "Silinip migration'larla yeniden oluşturulacak ve örnek veri yüklenecek."
    if (-not $Onayla) {
        $cevap = Read-Host "Devam etmek için E yazın"
        if ($cevap -notin @('E', 'e')) {
            Write-Host "İptal edildi, hiçbir şey değişmedi."
            exit 0
        }
    }

    # Kullanım kontrolü: EF'in silme komutu açık bağlantıları zorla keser. Çalışan uygulamanın
    # veya Visual Studio'daki bir sorgu penceresinin altından veritabanı silinmesin diye önce bakılır.
    $masterAyar = New-Object System.Data.SqlClient.SqlConnectionStringBuilder $baglantiDizesi
    $masterAyar['Initial Catalog'] = 'master' # builder bir sözlük; PowerShell'de özellik ataması çalışmaz
    $master = New-Object System.Data.SqlClient.SqlConnection $masterAyar.ConnectionString
    try {
        $master.Open()
    } catch {
        Durdur "Veritabanı sunucusuna bağlanılamadı ($($ayar.DataSource)). LocalDB'nin kurulu olduğunu 'sqllocaldb info' ile kontrol edin.`n$($_.Exception.InnerException.Message)"
    }
    try {
        $acikBaglanti = Sorgula $master "SELECT COUNT(*) FROM sys.dm_exec_sessions WHERE database_id = DB_ID(N'$veritabani') AND session_id <> @@SPID"
    } finally {
        $master.Dispose()
    }
    if ($acikBaglanti -gt 0) {
        Durdur ("Veritabanı kullanımda ($acikBaglanti açık bağlantı). Şunları kapatıp betiği tekrar çalıştırın:`n" +
            "  - Çalışan SuSporKiralama uygulaması`n" +
            "  - Visual Studio'da bu veritabanına bağlı SQL Server Object Explorer düğümü veya sorgu penceresi`n" +
            "    (Object Explorer'da sunucuya sağ tıklayıp 'Disconnect' yeterlidir)")
    }

    Write-Host ""
    Write-Host "1/2 Veritabanı siliniyor..." -ForegroundColor Cyan
    dotnet ef database drop --force -p $dataAccess
    if ($LASTEXITCODE -ne 0) {
        Durdur "Veritabanı silinemedi. Yukarıdaki çıktıya bakın; 'dotnet tool restore' yapılmamışsa önce onu çalıştırın."
    }

    Write-Host ""
    Write-Host "2/2 Migration'lar uygulanıyor ve örnek veri yükleniyor..." -ForegroundColor Cyan
    dotnet ef database update -p $dataAccess
    if ($LASTEXITCODE -ne 0) { Durdur "Veritabanı oluşturulamadı. Yukarıdaki çıktıya bakın." }

    # Özet: kayıt sayıları ve dashboard'da görünecek değerler.
    $baglanti = New-Object System.Data.SqlClient.SqlConnection $baglantiDizesi
    $baglanti.Open()
    try {
        Write-Host ""
        Write-Host "Kayıt sayıları" -ForegroundColor Green
        $tablolar = 'Personeller', 'Musteriler', 'Ekipmanlar', 'Kiralamalar', 'KiralamaDetaylari', 'Odemeler', 'HasarKayitlari'
        foreach ($tablo in $tablolar) {
            '  {0,-18} {1,4}' -f $tablo, (Sorgula $baglanti "SELECT COUNT(*) FROM [$tablo]")
        }

        # Formüller RaporServisi.DashboardOzeti ile aynıdır (enum'lar metin olarak saklanır).
        $bugun = "CAST(CAST(GETDATE() AS date) AS datetime2)"
        $ozet = [ordered]@{
            'Bugünkü gelir'          = "SELECT COALESCE(SUM(Tutar), 0) FROM Odemeler WHERE OdemeTarihi >= $bugun AND OdemeTarihi < DATEADD(day, 1, $bugun)"
            'Aktif kiralama'         = "SELECT COUNT(*) FROM Kiralamalar WHERE Durum = 'Aktif'"
            'Gecikmiş kiralama'      = "SELECT COUNT(*) FROM Kiralamalar WHERE Durum = 'Aktif' AND PlanlananBitisZamani < GETDATE()"
            'Bugünkü rezervasyon'    = "SELECT COUNT(*) FROM Kiralamalar WHERE Durum = 'Rezerve' AND BaslangicZamani >= $bugun AND BaslangicZamani < DATEADD(day, 1, $bugun)"
            'Bakımdaki ekipman'      = "SELECT COUNT(*) FROM Ekipmanlar WHERE Durum = 'Bakimda'"
            'Müsait ekipman'         = "SELECT COUNT(*) FROM Ekipmanlar WHERE Durum = 'Musait'"
        }
        Write-Host ""
        Write-Host "Dashboard özeti" -ForegroundColor Green
        foreach ($satir in $ozet.GetEnumerator()) {
            $deger = Sorgula $baglanti $satir.Value
            if ($satir.Key -eq 'Bugünkü gelir') { $deger = $deger.ToString('N2', [Globalization.CultureInfo]'tr-TR') + ' TL' }
            '  {0,-20} {1}' -f $satir.Key, $deger
        }
    } finally {
        $baglanti.Dispose()
    }

    Write-Host ""
    Write-Host "Demo veritabanı hazır. Giriş: admin / Admin123!" -ForegroundColor Green
} finally {
    Pop-Location
}
