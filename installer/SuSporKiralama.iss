; Su Sporları Kiralama kurulum paketi (Inno Setup 6).
; Elle değil scripts\setup-olustur.ps1 ile derlenir: betik önce uygulamayı publish\ klasörüne yayınlar.

#define UygulamaAdi "Su Sporları Kiralama"
#define ExeAdi "SuSporKiralama.UI.exe"
#define Kaynak "..\publish"

; Sürüm tek yerde, SuSporKiralama.UI.csproj'da durur; burada yayınlanan exe'den okunur (ör. 1.1.0).
#define Buyuk
#define Kucuk
#define Yama
#define Derleme
#expr GetVersionComponents(AddBackslash(SourcePath) + Kaynak + "\" + ExeAdi, Buyuk, Kucuk, Yama, Derleme)
#define Surum Str(Buyuk) + "." + Str(Kucuk) + "." + Str(Yama)

[Setup]
; AppId değişmez: yeni sürüm eskisinin üzerine kurulur, Denetim Masası'nda tek kayıt kalır.
AppId={{5E0C6B1D-7A43-4F0E-9C1B-2D8F64A7E311}
AppName={#UygulamaAdi}
AppVersion={#Surum}
AppPublisher=Mahmut Başcı
VersionInfoVersion={#Surum}
DefaultDirName={autopf}\SuSporKiralama
DefaultGroupName={#UygulamaAdi}
DisableProgramGroupPage=yes
UninstallDisplayName={#UygulamaAdi}
UninstallDisplayIcon={app}\{#ExeAdi}
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir=Output
OutputBaseFilename=SuSporKiralama-Setup-{#Surum}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "turkce"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; DevExpress'in tasarım zamanı DLL'leri dağıtılamaz; .pdb dosyaları kullanıcıya gerekmez.
Source: "{#Kaynak}\*"; DestDir: "{app}"; Excludes: "*.pdb,DevExpress.*.Design.dll,\appsettings.json"; Flags: recursesubdirs ignoreversion
; Yeniden kurulumda kullanıcının değiştirdiği ayarlar korunur.
Source: "{#Kaynak}\appsettings.json"; DestDir: "{app}"; Flags: onlyifdoesntexist

[Icons]
Name: "{autoprograms}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; Tasks: masaustu

[Run]
; Kurulum yönetici olarak çalışır ama uygulama asıl kullanıcıyla açılmalıdır: LocalDB veritabanı
; kullanıcıya özeldir, yönetici hesabıyla açılırsa veritabanı yanlış kullanıcıda oluşur.
Filename: "{app}\{#ExeAdi}"; Description: "Uygulamayı başlat"; Flags: postinstall nowait skipifsilent runasoriginaluser

; Kaldırma yalnızca kurulan dosyaları siler. Veritabanı, loglar (%LocalAppData%\SuSporKiralama) ve
; tema ayarı bilerek bırakılır; bu yüzden [UninstallDelete] bölümü yoktur.

[Code]
const
  LocalDbAnahtari = 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions';
  LocalDbSayfasi = 'https://learn.microsoft.com/tr-tr/sql/database-engine/configure-windows/sql-server-express-localdb';

function LocalDbKurulu(): Boolean;
var
  Surumler: TArrayOfString;
begin
  // Kurulu her LocalDB sürümü bu anahtarın altında bir alt anahtardır (ör. 16.0, 17.0).
  Result := RegGetSubkeyNames(HKLM64, LocalDbAnahtari, Surumler) and (GetArrayLength(Surumler) > 0);
end;

function InitializeSetup(): Boolean;
var
  HataKodu: Integer;
begin
  Result := True; // LocalDB sonradan da kurulabilir, kurulum engellenmez
  if LocalDbKurulu() then
    Exit;

  if SuppressibleMsgBox('Bu bilgisayarda SQL Server LocalDB bulunamadı.' + #13#10#13#10 +
      'Uygulama verilerini LocalDB''de saklar. Kuruluma devam edebilirsiniz, ancak uygulamayı açmadan önce ' +
      'LocalDB''yi yüklemeniz gerekir:' + #13#10 + LocalDbSayfasi + #13#10#13#10 +
      'İndirme sayfası şimdi açılsın mı?', mbInformation, MB_YESNO, IDNO) = IDYES then
    ShellExecAsOriginalUser('open', LocalDbSayfasi, '', '', SW_SHOWNORMAL, ewNoWait, HataKodu);
end;
