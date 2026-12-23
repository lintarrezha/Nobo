<#
.SYNOPSIS
  Membuat THIRD-PARTY-NOTICES.txt dari paket NuGet yang benar-benar dipakai Nobo.

.DESCRIPTION
  Skrip ini TIDAK menebak lisensi. Ia membaca:
    1. src\iLand\obj\project.assets.json  (daftar paket langsung dan turunan hasil restore)
    2. file .nuspec tiap paket di folder cache NuGet (berisi lisensi yang dinyatakan pembuat paket)
    3. file lisensi yang disertakan di dalam paket (bila ada)
  Paket yang lisensinya tidak jelas ditandai "PERLU DIPERIKSA MANUAL" dan dicetak di akhir.

  Skrip hanya MEMBACA file lokal dan menjalankan "dotnet restore". Tidak ada data yang dikirim.

.EXAMPLE
  powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\generate-third-party-notices.ps1

.EXAMPLE
  powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\generate-third-party-notices.ps1 -SkipRestore
#>
param(
    # Lokasi file proyek, relatif terhadap root repo (folder induk dari folder tools)
    [string]$ProjectPath = "src\iLand\iLand.csproj",
    # Nama file hasil, ditulis di root repo
    [string]$OutputName = "THIRD-PARTY-NOTICES.txt",
    # Lewati dotnet restore bila project.assets.json sudah terbaru
    [switch]$SkipRestore
)

$ErrorActionPreference = "Stop"

# Root repo = satu tingkat di atas folder tempat skrip ini berada
$repoRoot = Split-Path -Parent $PSScriptRoot
$projectFull = Join-Path $repoRoot $ProjectPath
if (-not (Test-Path $projectFull)) {
    throw "File proyek tidak ditemukan: $projectFull"
}
$projectDir = Split-Path -Parent $projectFull
$assetsPath = Join-Path $projectDir "obj\project.assets.json"
$outputPath = Join-Path $repoRoot $OutputName

# --- 1. Restore agar project.assets.json terbaru ---------------------------------
if (-not $SkipRestore) {
    Write-Host "Menjalankan dotnet restore ..."
    & dotnet restore $projectFull | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "dotnet restore gagal (kode $LASTEXITCODE)." }
}
if (-not (Test-Path $assetsPath)) {
    throw "project.assets.json tidak ada: $assetsPath. Jalankan tanpa -SkipRestore."
}

# --- 2. Baca daftar paket ------------------------------------------------------------
$assets = Get-Content -Raw -Path $assetsPath | ConvertFrom-Json

# Folder cache paket NuGet (biasanya C:\Users\<nama>\.nuget\packages\)
$packageFolders = @($assets.packageFolders.PSObject.Properties | ForEach-Object { $_.Name })
if ($packageFolders.Count -eq 0) { throw "packageFolders kosong di project.assets.json." }

$packages = @()
foreach ($prop in $assets.libraries.PSObject.Properties) {
    $lib = $prop.Value
    if ($lib.type -ne "package") { continue }   # lewati referensi proyek
    $packages += [pscustomobject]@{
        Key  = $prop.Name           # contoh: NAudio.Wasapi/3.3.0
        Path = $lib.path            # contoh: naudio.wasapi/3.3.0
    }
}
$packages = $packages | Sort-Object Key
Write-Host ("Ditemukan {0} paket NuGet." -f $packages.Count)

# --- 3. Fungsi bantu baca nuspec ---------------------------------------------------
function Get-NuspecText($xml, [string]$name) {
    $node = $xml.SelectSingleNode("//*[local-name()='metadata']/*[local-name()='$name']")
    if ($null -eq $node) { return "" }
    return $node.InnerText.Trim()
}

$sb = New-Object System.Text.StringBuilder
$needsReview = @()
$usedLicenses = @{}   # ekspresi SPDX yang dipakai paket (untuk teks lisensi di akhir)

[void]$sb.AppendLine("THIRD-PARTY NOTICES")
[void]$sb.AppendLine("===================")
[void]$sb.AppendLine("")
[void]$sb.AppendLine("Nobo includes the third-party components listed below. Each component is")
[void]$sb.AppendLine("distributed under its own license. This file was generated from the NuGet")
[void]$sb.AppendLine("packages used by the build (license information as declared by each package).")
[void]$sb.AppendLine("")
[void]$sb.AppendLine("Generated on: " + (Get-Date -Format "yyyy-MM-dd"))
[void]$sb.AppendLine("")
[void]$sb.AppendLine("--------------------------------------------------------------------------------")
[void]$sb.AppendLine("Microsoft .NET runtime and Windows Presentation Foundation (WPF)")
[void]$sb.AppendLine("--------------------------------------------------------------------------------")
[void]$sb.AppendLine("The self-contained build bundles the .NET runtime and WPF libraries from Microsoft.")
[void]$sb.AppendLine("License and notices: https://github.com/dotnet/runtime/blob/main/LICENSE.TXT")
[void]$sb.AppendLine("                     https://github.com/dotnet/wpf/blob/main/LICENSE.TXT")
[void]$sb.AppendLine("(These two lines are fixed text, not read from a package. Verify before release.)")
[void]$sb.AppendLine("")

# --- 4. Tiap paket -----------------------------------------------------------------------
foreach ($pkg in $packages) {
    $pkgDir = $null
    foreach ($folder in $packageFolders) {
        $candidate = Join-Path $folder ($pkg.Path -replace "/", "\")
        if (Test-Path $candidate) { $pkgDir = $candidate; break }
    }

    [void]$sb.AppendLine("--------------------------------------------------------------------------------")
    [void]$sb.AppendLine($pkg.Key)
    [void]$sb.AppendLine("--------------------------------------------------------------------------------")

    if ($null -eq $pkgDir) {
        [void]$sb.AppendLine("License: PERLU DIPERIKSA MANUAL (folder paket tidak ditemukan di cache NuGet)")
        [void]$sb.AppendLine("")
        $needsReview += ($pkg.Key + " (folder paket tidak ditemukan)")
        continue
    }

    $nuspecFile = Get-ChildItem -Path $pkgDir -Filter "*.nuspec" -File | Select-Object -First 1
    if ($null -eq $nuspecFile) {
        [void]$sb.AppendLine("License: PERLU DIPERIKSA MANUAL (file .nuspec tidak ada)")
        [void]$sb.AppendLine("")
        $needsReview += ($pkg.Key + " (.nuspec tidak ada)")
        continue
    }

    [xml]$nuspec = Get-Content -Raw -Path $nuspecFile.FullName
    $authors = Get-NuspecText $nuspec "authors"
    $copyright = Get-NuspecText $nuspec "copyright"
    $projectUrl = Get-NuspecText $nuspec "projectUrl"
    $licenseUrl = Get-NuspecText $nuspec "licenseUrl"

    $licenseNode = $nuspec.SelectSingleNode("//*[local-name()='metadata']/*[local-name()='license']")

    if ($authors)    { [void]$sb.AppendLine("Authors:    " + $authors) }
    if ($copyright)  { [void]$sb.AppendLine("Copyright:  " + $copyright) }
    if ($projectUrl) { [void]$sb.AppendLine("Project:    " + $projectUrl) }

    $licenseText = ""
    $licenseKnown = $false

    if ($null -ne $licenseNode) {
        $licenseType = $licenseNode.GetAttribute("type")
        $licenseValue = $licenseNode.InnerText.Trim()

        if ($licenseType -eq "expression") {
            [void]$sb.AppendLine("License:    " + $licenseValue + "  (SPDX expression)")
            [void]$sb.AppendLine("License URL: https://licenses.nuget.org/" + $licenseValue)
            $usedLicenses[$licenseValue] = $true
            $licenseKnown = $true
        }
        elseif ($licenseType -eq "file") {
            $licenseFile = Join-Path $pkgDir ($licenseValue -replace "/", "\")
            [void]$sb.AppendLine("License:    see text below (file: " + $licenseValue + ")")
            if (Test-Path $licenseFile) {
                $licenseText = (Get-Content -Raw -Path $licenseFile).Trim()
                $licenseKnown = $true
            }
        }
    }

    if (-not $licenseKnown) {
        if ($licenseUrl) {
            [void]$sb.AppendLine("License URL: " + $licenseUrl)
            [void]$sb.AppendLine("License:    PERLU DIPERIKSA MANUAL (paket hanya memberi licenseUrl)")
            $needsReview += ($pkg.Key + " (hanya licenseUrl: " + $licenseUrl + ")")
        }
        else {
            [void]$sb.AppendLine("License:    PERLU DIPERIKSA MANUAL (tidak dinyatakan di .nuspec)")
            $needsReview += ($pkg.Key + " (tidak ada informasi lisensi)")
        }
    }

    if ($licenseText) {
        [void]$sb.AppendLine("")
        [void]$sb.AppendLine($licenseText)
    }

    # Jika paket membawa file NOTICE (diwajibkan Apache-2.0 pasal 4d), sertakan isinya
    $noticeFile = Get-ChildItem -Path $pkgDir -File | Where-Object { $_.Name -match '^NOTICE(\.txt|\.md)?$' } | Select-Object -First 1
    if ($null -ne $noticeFile) {
        [void]$sb.AppendLine("")
        [void]$sb.AppendLine("NOTICE:")
        [void]$sb.AppendLine((Get-Content -Raw -Path $noticeFile.FullName).Trim())
    }
    [void]$sb.AppendLine("")
}

# --- 4b. Teks lisensi lengkap untuk tiap ekspresi SPDX yang dipakai --------------
$licenseDir = Join-Path $PSScriptRoot "licenses"
[void]$sb.AppendLine("================================================================================")
[void]$sb.AppendLine("LICENSE TEXTS")
[void]$sb.AppendLine("================================================================================")
[void]$sb.AppendLine("")
foreach ($expr in ($usedLicenses.Keys | Sort-Object)) {
    $textFile = Join-Path $licenseDir ($expr + ".txt")
    [void]$sb.AppendLine("--------------------------------------------------------------------------------")
    [void]$sb.AppendLine($expr)
    [void]$sb.AppendLine("--------------------------------------------------------------------------------")
    if (Test-Path $textFile) {
        [void]$sb.AppendLine((Get-Content -Raw -Path $textFile).TrimEnd())
    }
    else {
        [void]$sb.AppendLine("PERLU DIPERIKSA MANUAL: teks lisensi belum ada di tools\licenses\" + $expr + ".txt")
        $needsReview += ("Teks lisensi " + $expr + " belum ada di tools\licenses")
    }
    [void]$sb.AppendLine("")
}

# --- 5. Tulis hasil ---------------------------------------------------------------------
Set-Content -Path $outputPath -Value $sb.ToString() -Encoding UTF8
Write-Host ""
Write-Host ("Selesai: " + $outputPath)

if ($needsReview.Count -gt 0) {
    Write-Host ""
    Write-Host "PERLU DIPERIKSA MANUAL:" -ForegroundColor Yellow
    foreach ($item in $needsReview) { Write-Host ("  - " + $item) -ForegroundColor Yellow }
    Write-Host "Buka tautan lisensi tiap paket itu, lalu lengkapi file hasil secara manual."
}
else {
    Write-Host "Semua paket punya informasi lisensi yang jelas."
}
