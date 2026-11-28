# Wavemaster Portable Build Script
$AppName = "Wavemaster"
$Version = "1.0.0"
$BuildDir = "..\Wavemaster\bin\Release\net8.0-windows"
$DistDir = "..\Publish\Portable"
$TargetFolder = "$DistDir\$AppName-Portable-v$Version"
$ZipFile = "$DistDir\$AppName-Portable-v$Version.zip"

Write-Host "Building portable package for $AppName v$Version..." -ForegroundColor Cyan

# フォルダのクリーンアップと作成
if (Test-Path $TargetFolder) { Remove-Item $TargetFolder -Recurse -Force }
if (Test-Path $ZipFile) { Remove-Item $ZipFile -Force }
New-Item -ItemType Directory -Force -Path $TargetFolder | Out-Null

# バイナリとアセットのコピー
if (Test-Path $BuildDir) {
    Copy-Item "$BuildDir\*" $TargetFolder -Recurse -Force
} else {
    Write-Error "Build directory not found: $BuildDir. Please build the project in Release mode first."
    exit 1
}

# 外部依存（ffmpeg.exe）がルートにあれば同梱
$FfmpegSource = "..\ffmpeg.exe"
if (Test-Path $FfmpegSource) {
    Copy-Item $FfmpegSource $TargetFolder -Force
} else {
    Write-Warning "ffmpeg.exe not found in root. MP4 recording may require manual placement."
}

# ポータブル版であることを示す空ファイル（任意）
New-Item -ItemType File -Path "$TargetFolder\portable.flag" | Out-Null

# ZIPに圧縮
Compress-Archive -Path "$TargetFolder\*" -DestinationPath $ZipFile -Force

Write-Host "Portable package successfully created at: $ZipFile" -ForegroundColor Green
