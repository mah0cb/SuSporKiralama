<#
.SYNOPSIS
    Kurulum paketini (setup.exe) oluşturur: uygulamayı yayınlar ve Inno Setup ile paketler.
.EXAMPLE
    .\scripts\setup-olustur.ps1
#>

$ErrorActionPreference = 'Stop'

$kok = Split-Path $PSScriptRoot -Parent
$ui = Join-Path $kok 'src\SuSporKiralama.UI'
$yayin = Join-Path $kok 'publish'
$cikti = Join-Path $kok 'installer\Output'

# 1) Inno Setup derleyicisi: tüm kullanıcılar için veya yalnızca bu kullanıcı için kurulmuş olabilir.
$iscc = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) {
    throw 'ISCC.exe bulunamadı. Inno Setup 6''yı kurun: https://jrsoftware.org/isdl.php'
}

# 2) Yayınlama. self-contained: hedef bilgisayarda .NET kurulu olması gerekmez.
#    Klasör önce silinir; eski bir yayından kalan dosya pakete girmesin.
if (Test-Path $yayin) { Remove-Item $yayin -Recurse -Force }
Write-Host 'Uygulama yayınlanıyor...'
dotnet publish $ui -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -p:SatelliteResourceLanguages=tr -o $yayin --nologo
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish başarısız oldu.' }

# 3) Ayar dosyası: yerel appsettings.json değil, repodaki örnek dosya pakete girer.
$ornek = Join-Path $ui 'appsettings.example.json'
if ((Get-Content $ornek -Raw -Encoding UTF8 | ConvertFrom-Json).Claude.ApiAnahtari) {
    throw 'appsettings.example.json içinde API anahtarı var; paket oluşturulmadı.'
}
Copy-Item $ornek (Join-Path $yayin 'appsettings.json')

# 4) Kurulum paketi
Write-Host 'Kurulum paketi derleniyor (birkaç dakika sürebilir)...'
& $iscc /Qp (Join-Path $kok 'installer\SuSporKiralama.iss')
if ($LASTEXITCODE -ne 0) { throw 'Inno Setup derlemesi başarısız oldu.' }

$setup = Get-ChildItem $cikti -Filter 'SuSporKiralama-Setup-*.exe' | Sort-Object LastWriteTime | Select-Object -Last 1
Write-Host ''
Write-Host "Kurulum paketi hazır: $($setup.FullName) ($([math]::Round($setup.Length / 1MB)) MB)" -ForegroundColor Green
