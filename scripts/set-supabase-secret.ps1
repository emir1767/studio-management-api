# Supabase bağlantısını yalnızca bu bilgisayarın user-secrets deposuna kaydeder.
# Güçlü bir parola üretir, bağlantı dizesini kaydeder ve studio_backend rolüne
# parolayı atayan SQL satırını panoya kopyalar. Parola ekrana yazılmaz, dosyaya kaydedilmez.
# Kullanım (proje klasöründe):
#   powershell -ExecutionPolicy Bypass -File scripts/set-supabase-secret.ps1 -ProjectRef <ref> -PoolerHost <host> -RootCertificate <crt yolu>
param(
    [Parameter(Mandatory)] [string] $ProjectRef,
    [Parameter(Mandatory)] [string] $PoolerHost,
    [int] $Port = 5432,
    [Parameter(Mandatory)] [string] $RootCertificate
)
$ErrorActionPreference = 'Stop'
if (-not (Test-Path $RootCertificate)) { throw "Sertifika bulunamadı: $RootCertificate" }

# Yalnızca harf ve rakam: bağlantı dizesinde kodlama gerektirmez.
$chars = [char[]]'ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789'
$bytes = [byte[]]::new(32)
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$password = -join ($bytes | ForEach-Object { $chars[$_ % $chars.Length] })

$cert = (Resolve-Path $RootCertificate).Path
$connection = "Host=$PoolerHost;Port=$Port;Database=postgres;Username=studio_backend.$ProjectRef;Password=$password;SSL Mode=VerifyFull;Root Certificate=$cert;Timeout=15"
Push-Location (Split-Path $PSScriptRoot)
try { dotnet user-secrets set "ConnectionStrings:StudioDatabase" $connection | Out-Null }
finally { Pop-Location }

Set-Clipboard -Value "ALTER ROLE studio_backend PASSWORD '$password';"
Write-Host "Bağlantı user-secrets'e kaydedildi." -ForegroundColor Green
Write-Host "Parola satırı panoya kopyalandı: Supabase SQL Editor'a Ctrl+V ile yapıştırıp Run'a basın." -ForegroundColor Yellow
