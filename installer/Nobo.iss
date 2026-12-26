; =============================================================================
; Installer Nobo (Inno Setup 6.3 atau lebih baru)
; Cara membuat: jalankan installer\build-installer.ps1 (lihat file itu).
; Versi dikirim oleh skrip build lewat /DMyAppVersion=..., diambil dari iLand.csproj.
; =============================================================================

#ifndef MyAppVersion
  #define MyAppVersion "0.1.0"
#endif
#define MyAppName "Nobo"
#define MyAppExeName "Nobo.exe"
#define MyAppPublisher "Lintar Rezha"

[Setup]
; AppId mengenali aplikasi yang sama saat update dan uninstall. JANGAN diubah setelah rilis pertama.
AppId={{4149794A-9D26-4565-8D46-1EFF0FA4402C}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppCopyright=Copyright (c) 2026 {#MyAppPublisher}
VersionInfoVersion={#MyAppVersion}
VersionInfoProductName={#MyAppName}

; Per-pengguna: tanpa UAC dan tanpa hak administrator. Terpasang di %LOCALAPPDATA%\Programs\Nobo.
PrivilegesRequired=lowest
DefaultDirName={autopf}\{#MyAppName}
DisableProgramGroupPage=yes

; Hanya Windows 10 versi 2004 (19041) ke atas, 64-bit.
MinVersion=10.0.19041
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

; Nobo membuat mutex ini saat berjalan (App.xaml.cs, MutexName). Setup dan Uninstall
; akan meminta pengguna menutup Nobo (Exit di tray) bila mutex-nya masih ada.
; Nama mutex membedakan huruf besar dan kecil.
AppMutex=Nobo.SingleInstance.Mutex
CloseApplications=no

OutputDir=..\artifacts\installer
OutputBaseFilename=NoboSetup
SetupIconFile=..\src\iLand\Assets\Nobo.ico
; Gambar wizard (halaman Welcome dan Finished). Setup memilih ukuran yang paling cocok dengan DPI layar.
WizardImageFile=wizard\wizard-large-100.bmp,wizard\wizard-large-125.bmp,wizard\wizard-large-150.bmp
; Gambar kecil di pojok kanan atas halaman lain. Satu berkas saja, supaya tidak ikut melar.
WizardSmallImageFile=wizard\wizard-small.bmp
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Shortcuts:"; Flags: unchecked
Name: "startwithwindows"; Description: "Start Nobo when I sign in to Windows"; GroupDescription: "Startup:"; Flags: unchecked

[Files]
; Hasil dotnet publish (self-contained win-x64). File .pdb tidak ikut dipasang.
Source: "..\artifacts\publish\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Registry]
; Sama persis dengan yang ditulis StartupService: HKCU\...\Run, nilai "Nobo", path dalam tanda kutip.
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "{#MyAppName}"; ValueData: """{app}\{#MyAppExeName}"""; Flags: uninsdeletevalue; Tasks: startwithwindows

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch Nobo"; Flags: nowait postinstall skipifsilent

[Code]
// Saat uninstall: hapus entri Start with Windows (walau dinyalakan lewat Settings, bukan installer),
// lalu tanyakan apakah data pengguna ikut dihapus. Bawaannya TIDAK dihapus.
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  DataDir: String;
begin
  if CurUninstallStep = usPostUninstall then
  begin
    RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'Nobo');

    DataDir := ExpandConstant('{userappdata}\Nobo');
    if DirExists(DataDir) and (not UninstallSilent) then
    begin
      if MsgBox('Also delete your Nobo settings, to-do list, shelf and logs?' + #13#10 + #13#10 + DataDir,
                mbConfirmation, MB_YESNO or MB_DEFBUTTON2) = IDYES then
        DelTree(DataDir, True, True, True);
    end;
  end;
end;
