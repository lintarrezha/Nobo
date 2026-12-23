<#
.SYNOPSIS
  Membuat NoboSetup.exe: publish Release self-contained win-x64, lalu kompilasi installer Inno Setup.

.DESCRIPTION
  Langkah:
    1. dotnet publish (Release, win-x64, self-contained) ke artifacts\publish
    2. Kompilasi installer\Nobo.iss dengan ISCC.exe (compiler Inno Setup 6.3 atau lebih baru)
    3. Cetak lokasi, ukuran, dan SHA-256 hasilnya (artifacts\installer\NoboSetup.exe)

  Prasyarat: Inno Setup terpasang (https://jrsoftware.org/isdl.php).
  Skrip ini hanya bekerja di folder repo. Tidak ada data yang dikirim ke mana pun.

.EXAMPLE
  powershell -NoProfile -ExecutionPolicy Bypass -File .\installer\build-installer.ps1

.EXAMPLE
  powershell -NoProfile -ExecutionPolicy Bypass -File .\installer\build-installer.ps1 -SkipPublish
#>
param(
    # Lewati dotnet publish bila artifacts\publish sudah terbaru (hanya kompilasi ulang installer)
    [switch]$SkipPublish,
    # Isi bila ISCC.exe ada di lokasi lain
    [string]$IsccPath = ""
)

$ErrorActionPreference = "Stop"

$repoRoot   = Split-Path -Parent $PSScriptRoot
$project    = Join-Path $repoRoot "src\iLand\iLand.csproj"
$publishDir = Join-Path $repoRoot "artifacts\publish"
$issFile    = Join-Path $PSScriptRoot "Nobo.iss"
$setupFile  = Join-Path $repoRoot "artifacts\installer\NoboSetup.exe"

if (-not (Test-Path $project)) { throw "File proyek tidak ditemukan: $project" }
if (-not (Test-Path $issFile)) { throw "Skrip installer tidak ditemukan: $issFile" }
foreach ($needed in @("LICENSE", "THIRD-PARTY-NOTICES.txt")) {
    if (-not (Test-Path (Join-Path $repoRoot $needed))) {
        throw "File $needed tidak ada di root repo. Buat dulu (lihat tools\generate-third-party-notices.ps1)."
    }
}

# --- Versi dari csproj -----------------------------------------------------------------
[xml]$csproj = Get-Content -Raw -Path $project
$versionNode = $csproj.SelectSingleNode("//Version")
if ($null -eq $versionNode -or -not $versionNode.InnerText.Trim()) { throw "Elemen <Version> tidak ditemukan di iLand.csproj." }
$version = $versionNode.InnerText.Trim()
Write-Host "Versi aplikasi: $version"

# --- 1. Publish ---------------------------------------------------------------------------
if (-not $SkipPublish) {
    if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }   # buang sisa file lama
    Write-Host "Menjalankan dotnet publish (Release, win-x64, self-contained) ..."
    & dotnet publish $project -c Release -r win-x64 --self-contained true -o $publishDir
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish gagal (kode $LASTEXITCODE)." }
}
if (-not (Test-Path (Join-Path $publishDir "Nobo.exe"))) {
    throw "Nobo.exe tidak ada di $publishDir. Jalankan tanpa -SkipPublish."
}

# --- 2. Cari ISCC.exe ---------------------------------------------------------------------
if (-not $IsccPath) {
    $candidates = @(
        (Join-Path ${env:ProgramFiles(x86)} "Inno Setup 6\ISCC.exe"),
        (Join-Path $env:ProgramFiles "Inno Setup 6\ISCC.exe"),
        (Join-Path $env:LOCALAPPDATA "Programs\Inno Setup 6\ISCC.exe"),
        (Join-Path $env:ProgramFiles "Inno Setup 7\ISCC.exe"),
        (Join-Path $env:LOCALAPPDATA "Programs\Inno Setup 7\ISCC.exe")
    )
    foreach ($candidate in $candidates) {
        if ($candidate -and (Test-Path $candidate)) { $IsccPath = $candidate; break }
    }
    if (-not $IsccPath) {
        $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue
        if ($null -ne $cmd) { $IsccPath = $cmd.Source }
    }
}
if (-not $IsccPath -or -not (Test-Path $IsccPath)) {
    throw "ISCC.exe tidak ditemukan. Pasang Inno Setup (https://jrsoftware.org/isdl.php) atau beri -IsccPath."
}
Write-Host "Compiler: $IsccPath"

# --- 3. Kompilasi installer ---------------------------------------------------------------
& $IsccPath "/DMyAppVersion=$version" $issFile
if ($LASTEXITCODE -ne 0) { throw "Kompilasi installer gagal (kode $LASTEXITCODE)." }

if (-not (Test-Path $setupFile)) { throw "NoboSetup.exe tidak terbentuk di $setupFile." }
$info = Get-Item $setupFile
$hash = (Get-FileHash -Algorithm SHA256 -Path $setupFile).Hash
Write-Host ""
Write-Host "Selesai."
Write-Host ("  File   : " + $info.FullName)
Write-Host ("  Ukuran : {0:N1} MB" -f ($info.Length / 1MB))
Write-Host ("  SHA-256: " + $hash)
