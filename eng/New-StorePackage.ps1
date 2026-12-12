param(
    [Parameter(Mandatory)] [string] $PublishDirectory,
    [Parameter(Mandatory)] [string] $OutputFile,
    [Parameter(Mandatory)] [string] $PackageName,
    [Parameter(Mandatory)] [string] $Publisher,
    [Parameter(Mandatory)] [string] $PublisherDisplayName,
    [Parameter(Mandatory)] [string] $Version
)

$ErrorActionPreference = 'Stop'
if ($PackageName -notmatch '^[A-Za-z0-9][A-Za-z0-9.-]{2,49}$') {
    throw 'PackageName must be the package identity name assigned in Partner Center.'
}
if ($Publisher -notmatch '^CN=.+') {
    throw 'Publisher must be the exact publisher identity from Partner Center, starting with CN=.'
}
if ([string]::IsNullOrWhiteSpace($PublisherDisplayName)) {
    throw 'PublisherDisplayName is required.'
}
if ($Version -notmatch '^\d+\.\d+\.\d+\.0$') {
    throw 'Store package version must have four components and end in .0.'
}
$packageVersion = [version]$Version
if (@($packageVersion.Major, $packageVersion.Minor, $packageVersion.Build) | Where-Object { $_ -gt 65535 }) {
    throw 'Each package version component must be at most 65535.'
}

$publish = (Resolve-Path -LiteralPath $PublishDirectory).Path
$exe = Join-Path $publish 'BasisschoolRekenen.WinUI.exe'
$icon = Join-Path $publish 'Assets\AppIcon.png'
if (-not (Test-Path -LiteralPath $exe) -or -not (Test-Path -LiteralPath $icon)) {
    throw 'The publish directory must contain the application executable and Assets\AppIcon.png.'
}
$makeAppx = Get-ChildItem -LiteralPath "${env:ProgramFiles(x86)}\Windows Kits\10\bin" -Filter MakeAppx.exe -Recurse |
    Where-Object { $_.Directory.Name -eq 'x64' } |
    Sort-Object FullName -Descending | Select-Object -First 1
if ($null -eq $makeAppx) { throw 'Windows SDK MakeAppx.exe was not found.' }

$output = [System.IO.Path]::GetFullPath($OutputFile)
$outputDirectory = Split-Path -Parent $output
New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null
$stage = Join-Path ([System.IO.Path]::GetTempPath()) ("basisschool-msix-" + [guid]::NewGuid())
try {
    New-Item -ItemType Directory -Path $stage | Out-Null
    Copy-Item -Path (Join-Path $publish '*') -Destination $stage -Recurse
    $logos = Join-Path $stage 'StoreAssets'
    New-Item -ItemType Directory -Path $logos | Out-Null
    Add-Type -AssemblyName System.Drawing
    $source = [System.Drawing.Image]::FromFile($icon)
    try {
        foreach ($size in 44, 50, 150) {
            $bitmap = [System.Drawing.Bitmap]::new($size, $size)
            $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
            try {
                $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
                $graphics.DrawImage($source, 0, 0, $size, $size)
                $bitmap.Save((Join-Path $logos "Logo$size.png"), [System.Drawing.Imaging.ImageFormat]::Png)
            } finally { $graphics.Dispose(); $bitmap.Dispose() }
        }
    } finally { $source.Dispose() }

    $name = [System.Security.SecurityElement]::Escape($PackageName)
    $publisherValue = [System.Security.SecurityElement]::Escape($Publisher)
    $displayName = [System.Security.SecurityElement]::Escape($PublisherDisplayName)
    $manifest = @"
<?xml version="1.0" encoding="utf-8"?>
<Package xmlns="http://schemas.microsoft.com/appx/manifest/foundation/windows10"
         xmlns:uap="http://schemas.microsoft.com/appx/manifest/uap/windows10"
         xmlns:rescap="http://schemas.microsoft.com/appx/manifest/foundation/windows10/restrictedcapabilities"
         IgnorableNamespaces="uap rescap">
  <Identity Name="$name" Publisher="$publisherValue" Version="$Version" ProcessorArchitecture="x64" />
  <Properties>
    <DisplayName>Basisschool Rekenen</DisplayName>
    <PublisherDisplayName>$displayName</PublisherDisplayName>
    <Logo>StoreAssets\Logo50.png</Logo>
  </Properties>
  <Dependencies>
    <TargetDeviceFamily Name="Windows.Desktop" MinVersion="10.0.22000.0" MaxVersionTested="10.0.26100.0" />
  </Dependencies>
  <Resources><Resource Language="nl-NL" /><Resource Language="en-US" /></Resources>
  <Applications>
    <Application Id="App" Executable="BasisschoolRekenen.WinUI.exe" EntryPoint="Windows.FullTrustApplication">
      <uap:VisualElements DisplayName="Basisschool Rekenen" Description="Oefen rekenen in je eigen tempo"
                          BackgroundColor="#FFFFFF" Square150x150Logo="StoreAssets\Logo150.png"
                          Square44x44Logo="StoreAssets\Logo44.png" />
    </Application>
  </Applications>
  <Capabilities><rescap:Capability Name="runFullTrust" /></Capabilities>
</Package>
"@
    Set-Content -LiteralPath (Join-Path $stage 'AppxManifest.xml') -Value $manifest -Encoding utf8
    & $makeAppx.FullName pack /d $stage /p $output /o
    if ($LASTEXITCODE -ne 0) { throw "MakeAppx failed with exit code $LASTEXITCODE." }
    Write-Output "Unsigned Store package created: $output"
} finally {
    if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
}
