# SPDX-License-Identifier: MIT
# VBWR B
#
# Project: HelpMe
# Repository: https://github.com/umbertotechnopreneur/PromptMeUp
# Creator: Umberto Giacobbi | https://umbertogiacobbi.biz
#
# VibeWare: Human intent, AI execution, and plenty of tokens
# Manifesto: https://umbertogiacobbi.biz/vibeware/manifesto
#
# Modified with AI: OpenAI Codex; added this header on 2026-10-10.
# Human guidance: Umberto Giacobbi; requested VibeWare branding.
#
# Copyright (c) 2026 Umberto Giacobbi
# License: MIT - see LICENSE
#
# VBWR E

<#
.SYNOPSIS
  Package a prepared Windows publish folder as an MSIX with a Start-menu launcher and hm execution alias.
.DESCRIPTION
  Requires a framework-dependent, non-single-file publish folder with exported notices,
  and Windows SDK packaging tools. Signed packages require the configured official
  Certum code-signing certificate in CurrentUser\My. Creates a new directory below
  artifacts; never installs the package, changes certificate trust or PATH, or launches it.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateNotNullOrEmpty()][string]$PublishDirectory,
    [string]$OutputDirectory,
    [ValidatePattern('^[A-Fa-f0-9]{40}$')][string]$CertificateThumbprint,
    [ValidateSet('x64', 'arm64')][string]$Architecture = 'x64',
    [ValidateSet('Debug', 'Store', 'Private')][string]$Channel = 'Debug',
    [ValidatePattern('^\d+\.\d+\.\d+\.\d+$')][string]$Version,
    [switch]$Unsigned,
    [string]$SdkBinDirectory,
    [uri]$TimestampServer
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\bundled-skills.ps1')
$bundledSkillFiles = @(Get-BundledSkillFiles)
if (-not $IsWindows) { throw 'MSIX packaging and certificate-store signing require Windows.' }
if ($Channel -eq 'Store' -and $env:GITHUB_ACTIONS -ne 'true') { throw 'Store MSIX packages are built only in GitHub Actions.' }
if ($Channel -eq 'Debug' -and $Unsigned) { throw 'Local Debug MSIX packages require the official Certum signing certificate.' }
if ($Channel -eq 'Private' -and $Unsigned) { throw 'Private MSIX packages require the official signing certificate.' }
if ($Unsigned -and -not [string]::IsNullOrWhiteSpace($CertificateThumbprint)) {
    throw 'Unsigned packaging cannot use CertificateThumbprint.'
}
if (-not $Unsigned) {
    $officialThumbprint = [Environment]::GetEnvironmentVariable('VIBEWARE_RELEASE_CERTIFICATE_THUMBPRINT', 'Process')
    if ($officialThumbprint -notmatch '^[A-Fa-f0-9]{40}$') {
        throw 'Set VIBEWARE_RELEASE_CERTIFICATE_THUMBPRINT to the official Certum certificate thumbprint.'
    }
    if ([string]::IsNullOrWhiteSpace($CertificateThumbprint)) {
        $CertificateThumbprint = $officialThumbprint
    }
    if ($CertificateThumbprint -ine $officialThumbprint) {
        throw 'Signed MSIX packaging requires the configured official Certum certificate.'
    }
}
if ($Unsigned -and $null -ne $TimestampServer) {
    throw 'Unsigned packaging cannot use TimestampServer.'
}
# Store packages are unsigned submission artifacts; signed Debug packages are for local testing.

$repositoryRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..\..'))
$artifactsRoot = [IO.Path]::GetFullPath((Join-Path $repositoryRoot 'artifacts'))
$publishRoot = [IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetFullPath($PublishDirectory, $repositoryRoot))
$packageName = if ($Channel -eq 'Private') { 'VibeWare.HelpMe' } else { 'UmbertoGiacobbiDotBiz.HelpMe' }
$packagePublisher = if ($Channel -in @('Debug', 'Private')) {
    (Get-Item -LiteralPath "Cert:\CurrentUser\My\$CertificateThumbprint" -ErrorAction Stop).Subject
} else {
    'CN=82BCDD1C-1D59-48A0-9BDF-6352BE319510'
}
$packagePublisherDisplayName = if ($Channel -eq 'Private') { 'Umberto Giacobbi' } else { 'UmbertoGiacobbiDotBiz' }

function Assert-NoReparseAncestor {
    param([Parameter(Mandatory)][string]$Path)
    for ($candidate = $Path; -not [string]::IsNullOrEmpty($candidate); $candidate = [IO.Path]::GetDirectoryName($candidate)) {
        if (Test-Path -LiteralPath $candidate) {
            $item = Get-Item -LiteralPath $candidate -Force
            if (($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0) {
                throw "Package paths cannot pass through a link or junction: $candidate"
            }
        }
    }
}

function Get-PayloadFiles {
    param([Parameter(Mandatory)][string]$Directory)
    $pending = [Collections.Generic.Stack[string]]::new()
    $pending.Push($Directory)
    while ($pending.Count -gt 0) {
        foreach ($item in Get-ChildItem -LiteralPath $pending.Pop() -Force) {
            if (($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0) {
                throw "The publish folder contains a link or junction: $($item.FullName)"
            }
            if ($item.PSIsContainer) {
                $pending.Push($item.FullName)
                continue
            }
            $relative = [IO.Path]::GetRelativePath($Directory, $item.FullName).Replace('\', '/')
            # Keep Debug symbols beside the publish output, but never place them in the MSIX.
            if ($relative -match '^[^/]+\.pdb$') { continue }
            $allowed = $relative -match '^(?:[^/]+\.dll|(?:hm|createdump)\.exe|hm\.(?:deps|runtimeconfig)\.json|HelpMe\.ico|LICENSE|THIRD_PARTY_NOTICES\.md|THIRD_PARTY_INVENTORY\.json|BUILD_INFO\.txt|hm-path\.(?:ps1|sh))$' `
                -or $relative -match '^(?:prompt/[^/]+\.yaml|themes/[^/]+\.json|LICENSES/.+|[A-Za-z]{2,3}(?:-[A-Za-z0-9]+)*/[^/]+\.resources\.dll)$' `
                -or $relative -ceq 'docs/helpme-quick-reference.pdf' `
                -or $bundledSkillFiles -ccontains $relative
            if (-not $allowed) { throw "Unexpected publish content '$relative'. Use a clean publish folder with exported notices." }
            if ($item.Name -match '(?i)(?:^\.env(?:\.|$)|\.(?:db|sqlite|log|pfx|p12|pem|key)$)') {
                throw "Local data or credential files cannot be packaged: $relative"
            }
            $item
        }
    }
}

function Assert-PeArchitecture {
    param([Parameter(Mandatory)][string]$Path)
    $stream = [IO.File]::OpenRead($Path)
    $reader = [IO.BinaryReader]::new($stream)
    try {
        if ($stream.Length -lt 64 -or $reader.ReadUInt16() -ne 0x5A4D) { throw "Invalid Windows executable: $Path" }
        $stream.Position = 0x3C
        $offset = $reader.ReadInt32()
        if ($offset -lt 64 -or $offset -gt $stream.Length - 6) { throw "Invalid PE header: $Path" }
        $stream.Position = $offset
        if ($reader.ReadUInt32() -ne 0x00004550) { throw "Invalid PE signature: $Path" }
        $machine = $reader.ReadUInt16()
        $expected = if ($Architecture -eq 'x64') { 0x8664 } else { 0xAA64 }
        if ($machine -ne $expected) { throw "Published executable '$Path' does not match architecture '$Architecture'." }
    }
    finally { $reader.Dispose() }
}

function Invoke-SdkCommand {
    param([Parameter(Mandatory)][string]$Executable, [Parameter(Mandatory)][string[]]$Arguments)
    & $Executable @Arguments | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "$([IO.Path]::GetFileName($Executable)) failed with exit code $LASTEXITCODE." }
}

function New-PackageLogos {
    param([Parameter(Mandatory)][string]$Directory)
    $iconPath = Join-Path $repositoryRoot 'assets/HelpMe.ico'
    if (-not (Test-Path -LiteralPath $iconPath -PathType Leaf)) { throw 'The project icon is missing: assets/HelpMe.ico.' }
    Add-Type -AssemblyName System.Drawing
    $iconBytes = [IO.File]::ReadAllBytes($iconPath)
    if ($iconBytes.Length -lt 6 -or [BitConverter]::ToUInt16($iconBytes, 0) -ne 0 -or [BitConverter]::ToUInt16($iconBytes, 2) -ne 1) {
        throw 'The project icon has an invalid ICO header.'
    }
    $frameCount = [BitConverter]::ToUInt16($iconBytes, 4)
    $directoryEnd = 6 + (16 * $frameCount)
    if ($iconBytes.Length -lt $directoryEnd) { throw 'The project icon has an incomplete frame directory.' }
    $pngOffset = 0
    $pngLength = 0
    for ($index = 0; $index -lt $frameCount; $index++) {
        $entry = 6 + (16 * $index)
        # Read the zero-encoded 256px entry directly; native Icon selection can return a smaller frame.
        if ($iconBytes[$entry] -eq 0 -and $iconBytes[$entry + 1] -eq 0) {
            $pngLength = [BitConverter]::ToUInt32($iconBytes, $entry + 8)
            $pngOffset = [BitConverter]::ToUInt32($iconBytes, $entry + 12)
            break
        }
    }
    if ($pngLength -le 0 -or $pngOffset -lt $directoryEnd -or ([long]$pngOffset + $pngLength) -gt $iconBytes.Length) {
        throw 'The project icon must contain a complete 256-pixel frame.'
    }
    $sourceStream = [IO.MemoryStream]::new($iconBytes, [int]$pngOffset, [int]$pngLength, $false)
    try {
        $source = [Drawing.Image]::FromStream($sourceStream)
        try {
            if ($source.Width -ne 256 -or $source.Height -ne 256 -or $source.RawFormat.Guid -ne [Drawing.Imaging.ImageFormat]::Png.Guid) {
                throw 'The project icon must contain a 256-pixel PNG frame.'
            }
            New-Item -ItemType Directory -Path $Directory | Out-Null
            foreach ($size in @(44, 50, 150)) {
                $bitmap = [Drawing.Bitmap]::new($size, $size, [Drawing.Imaging.PixelFormat]::Format32bppArgb)
                $graphics = [Drawing.Graphics]::FromImage($bitmap)
                try {
                    $graphics.Clear([Drawing.Color]::Transparent)
                    $graphics.CompositingMode = [Drawing.Drawing2D.CompositingMode]::SourceCopy
                    $graphics.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
                    $graphics.PixelOffsetMode = [Drawing.Drawing2D.PixelOffsetMode]::HighQuality
                    $graphics.DrawImage($source, [Drawing.Rectangle]::new(0, 0, $size, $size))
                    $bitmap.Save((Join-Path $Directory "Logo$size.png"), [Drawing.Imaging.ImageFormat]::Png)
                }
                finally {
                    $graphics.Dispose()
                    $bitmap.Dispose()
                }
            }
        }
        finally { $source.Dispose() }
    }
    finally { $sourceStream.Dispose() }
}

if (-not (Test-Path -LiteralPath $publishRoot -PathType Container)) { throw 'PublishDirectory must be an existing prepared publish folder.' }
Assert-NoReparseAncestor $publishRoot
$files = @(Get-PayloadFiles $publishRoot)
foreach ($name in @('hm.exe', 'hm.dll', 'hm.deps.json', 'hm.runtimeconfig.json',
        'LICENSE', 'THIRD_PARTY_NOTICES.md', 'THIRD_PARTY_INVENTORY.json', 'prompt/chat-system.yaml', 'themes/cyan.json', 'LICENSES/README.md',
        'docs/helpme-quick-reference.pdf') + $bundledSkillFiles) {
    if (-not (Test-Path -LiteralPath (Join-Path $publishRoot $name) -PathType Leaf)) { throw "Prepared publish folder is missing '$name'." }
}
Assert-PeArchitecture (Join-Path $publishRoot 'hm.exe')
if ($files | Where-Object { $_.Name -in @('coreclr.dll', 'clrjit.dll', 'hostfxr.dll', 'hostpolicy.dll', 'System.Private.CoreLib.dll') }) {
    throw 'Publish HelpMe for the separately installed Microsoft .NET 10 runtime.'
}
$inventory = Get-Content -LiteralPath (Join-Path $publishRoot 'THIRD_PARTY_INVENTORY.json') -Raw | ConvertFrom-Json
if ($inventory.runtime -ne "win-$Architecture") { throw 'The exported license inventory does not match the requested runtime.' }
$runtimeConfig = Get-Content -LiteralPath (Join-Path $publishRoot 'hm.runtimeconfig.json') -Raw | ConvertFrom-Json -AsHashtable
$runtimeOptions = $runtimeConfig['runtimeOptions']
$framework = if ($runtimeOptions) { $runtimeOptions['framework'] }
if ($null -eq $framework -or $framework['name'] -ne 'Microsoft.NETCore.App' -or
    $framework['version'] -notmatch '^10\.\d+\.\d+$' -or $runtimeOptions.ContainsKey('includedFrameworks')) {
    throw 'Publish HelpMe for the separately installed Microsoft .NET 10 runtime.'
}

if ([string]::IsNullOrWhiteSpace($Version)) {
    $info = [Diagnostics.FileVersionInfo]::GetVersionInfo((Join-Path $publishRoot 'hm.exe'))
    $Version = @($info.FileMajorPart, $info.FileMinorPart, $info.FileBuildPart, $info.FilePrivatePart) -join '.'
}
if (@($Version.Split('.') | Where-Object { [long]$_ -gt 65535 }).Count -gt 0) { throw 'Every MSIX version component must be between 0 and 65535.' }
if ($Channel -eq 'Store' -and $Version -notmatch '^[1-9]\d*\.\d+\.\d+\.0$') {
    throw 'Store package versions must have a nonzero major version and end in .0.'
}
$minimumWindowsVersion = if ($Channel -eq 'Store') { '10.0.22000.0' } else { '10.0.19041.0' }
if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    $artifactChannel = $Channel.ToLowerInvariant()
    $OutputDirectory = Join-Path $artifactsRoot "$artifactChannel\$Version\$Architecture"
}
$outputRoot = [IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetFullPath($OutputDirectory, $repositoryRoot))
if (-not $outputRoot.StartsWith($artifactsRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'OutputDirectory must be a new subdirectory of the ignored artifacts directory in this repository.'
}
if (Test-Path -LiteralPath $outputRoot) { throw 'OutputDirectory already exists. Choose a fresh directory; existing output is never overwritten.' }
if ($outputRoot.StartsWith($publishRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
    throw 'The output directory cannot be inside the publish folder.'
}
Assert-NoReparseAncestor $outputRoot

$certificate = $null
if (-not $Unsigned) {
    $certificatePath = "Cert:\CurrentUser\My\$CertificateThumbprint"
    if (-not (Test-Path -LiteralPath $certificatePath)) { throw 'The requested certificate is not in CurrentUser\My.' }
    $certificate = Get-Item -LiteralPath $certificatePath
    if ($certificate.Issuer -notmatch 'Certum') {
        throw 'The configured official code-signing certificate must be issued by Certum.'
    }
    if (-not $certificate.HasPrivateKey -or [DateTime]::Now -lt $certificate.NotBefore -or [DateTime]::Now -gt $certificate.NotAfter) {
        throw 'The signing certificate must have an accessible private key and be within its validity period.'
    }
    $codeSigning = @($certificate.Extensions | Where-Object { $_ -is [Security.Cryptography.X509Certificates.X509EnhancedKeyUsageExtension] } |
        ForEach-Object { $_.EnhancedKeyUsages } | Where-Object { $_.Value -eq '1.3.6.1.5.5.7.3.3' })
    if ($codeSigning.Count -eq 0) { throw 'The selected certificate must include the Code Signing enhanced key usage.' }
    if (-not [string]::Equals($certificate.Subject, $packagePublisher, [StringComparison]::Ordinal)) {
        throw "The signing certificate subject must match the package publisher '$packagePublisher'."
    }
    if ($null -ne $TimestampServer -and (-not $TimestampServer.IsAbsoluteUri -or $TimestampServer.Scheme -ne 'https' `
            -or $TimestampServer.UserInfo -or $TimestampServer.Query -or $TimestampServer.Fragment)) {
        throw 'TimestampServer must be an absolute HTTPS URL without credentials, a query, or a fragment.'
    }
}
$escapedPublisher = [Security.SecurityElement]::Escape($packagePublisher)

if ([string]::IsNullOrWhiteSpace($SdkBinDirectory)) {
    $sdkRoot = Join-Path ([Environment]::GetFolderPath([Environment+SpecialFolder]::ProgramFilesX86)) 'Windows Kits/10/bin'
    $sdkHost = if ([Runtime.InteropServices.RuntimeInformation]::OSArchitecture -eq [Runtime.InteropServices.Architecture]::Arm64) { 'arm64' } else { 'x64' }
    $sdk = Get-ChildItem -LiteralPath $sdkRoot -Directory |
        Where-Object { $_.Name -match '^10\.\d+\.\d+\.0$' -and [version]$_.Name -ge [version]'10.0.19041.0' } |
        Sort-Object { [version]$_.Name } -Descending |
        Where-Object { (Test-Path -LiteralPath (Join-Path $_.FullName "$sdkHost/MakeAppx.exe")) -and
            (Test-Path -LiteralPath (Join-Path $_.FullName "$sdkHost/SignTool.exe")) } | Select-Object -First 1
    if ($null -eq $sdk) { throw 'Install a Windows 10/11 SDK or supply -SdkBinDirectory containing MakeAppx.exe and SignTool.exe.' }
    $SdkBinDirectory = Join-Path $sdk.FullName $sdkHost
}
$SdkBinDirectory = [IO.Path]::GetFullPath($SdkBinDirectory, $repositoryRoot)
$makeAppx = Join-Path $SdkBinDirectory 'MakeAppx.exe'
$signTool = if ($Unsigned) { $null } else { Join-Path $SdkBinDirectory 'SignTool.exe' }
foreach ($tool in @($makeAppx) + @($signTool | Where-Object { $null -ne $_ })) {
    if (-not (Test-Path -LiteralPath $tool -PathType Leaf)) { throw "Required Windows SDK tool is missing: $tool" }
}

$stage = Join-Path $outputRoot 'payload'
$launcherBuild = Join-Path $outputRoot '.launcher-build'
$launcherProject = Join-Path $repositoryRoot 'scripts/WindowsLauncher/HelpMe.Launcher.csproj'
$launcherConfiguration = if ($Channel -eq 'Store') { 'Release' } else { 'Debug' }
$launcherRuntime = "win-$Architecture"
$launcherStarted = $false
$outputCreated = $false
$ready = $false
$savedManifestPath = Join-Path $outputRoot 'AppxManifest.xml'
$packageFileName = if ($Unsigned) { "HelpMe-$Version-win-$Architecture.unsigned.msix" } else { "HelpMe-$Version-win-$Architecture.msix" }
$packagePath = Join-Path $outputRoot $packageFileName
try {
New-Item -ItemType Directory -Path $stage | Out-Null
$outputCreated = $true
foreach ($file in $files) {
    $target = Join-Path $stage ([IO.Path]::GetRelativePath($publishRoot, $file.FullName))
    New-Item -ItemType Directory -Path (Split-Path -Parent $target) -Force | Out-Null
    Copy-Item -LiteralPath $file.FullName -Destination $target
}
$launcherStarted = $true
& dotnet publish $launcherProject --configuration $launcherConfiguration --runtime $launcherRuntime --self-contained false `
    --artifacts-path $launcherBuild --output $stage -p:DebugType=None -p:DebugSymbols=false -p:RollForward=LatestMinor
if ($LASTEXITCODE -ne 0) { throw 'HelpMe Start launcher publish failed.' }
$launcherExecutable = Join-Path $stage 'HelpMe.Launcher.exe'
Assert-PeArchitecture $launcherExecutable
New-PackageLogos (Join-Path $stage 'Assets')
if ($Channel -in @('Debug', 'Private') -and -not $Unsigned) {
    $appSignArguments = @('sign', '/fd', 'SHA256', '/s', 'My', '/sha1', $CertificateThumbprint)
    if ($null -ne $TimestampServer) { $appSignArguments += @('/tr', $TimestampServer.AbsoluteUri, '/td', 'SHA256') }
    foreach ($executable in @((Join-Path $stage 'hm.exe'), $launcherExecutable)) {
        Invoke-SdkCommand $signTool ($appSignArguments + @($executable))
    }
}
$manifest = @"
<?xml version="1.0" encoding="utf-8"?>
<Package xmlns="http://schemas.microsoft.com/appx/manifest/foundation/windows10"
  xmlns:uap="http://schemas.microsoft.com/appx/manifest/uap/windows10"
  xmlns:uap5="http://schemas.microsoft.com/appx/manifest/uap/windows10/5"
  xmlns:uap10="http://schemas.microsoft.com/appx/manifest/uap/windows10/10"
  xmlns:rescap="http://schemas.microsoft.com/appx/manifest/foundation/windows10/restrictedcapabilities"
  IgnorableNamespaces="uap uap5 uap10 rescap">
  <Identity Name="$packageName" Publisher="$escapedPublisher" Version="$Version" ProcessorArchitecture="$Architecture" />
  <Properties>
    <DisplayName>HelpMe</DisplayName>
    <PublisherDisplayName>$packagePublisherDisplayName</PublisherDisplayName>
    <Logo>Assets\Logo50.png</Logo>
    <Description>Help with your next terminal command.</Description>
  </Properties>
  <Dependencies>
    <TargetDeviceFamily Name="Windows.Desktop" MinVersion="$minimumWindowsVersion" MaxVersionTested="10.0.26100.0" />
  </Dependencies>
  <Resources>
    <Resource Language="en-US" /><Resource Language="it-IT" /><Resource Language="fr-FR" />
    <Resource Language="de-DE" /><Resource Language="es-ES" /><Resource Language="vi-VN" />
  </Resources>
  <Applications>
    <Application Id="HelpMe" Executable="HelpMe.Launcher.exe"
      uap10:RuntimeBehavior="win32App" uap10:TrustLevel="mediumIL" uap10:Subsystem="windows"
      uap10:SupportsMultipleInstances="true">
      <uap:VisualElements DisplayName="HelpMe" Description="Help with your next terminal command."
        BackgroundColor="transparent" Square44x44Logo="Assets\Logo44.png"
        Square150x150Logo="Assets\Logo150.png" AppListEntry="default" />
      <Extensions>
        <uap5:Extension Category="windows.appExecutionAlias" Executable="hm.exe"
          uap10:RuntimeBehavior="win32App" uap10:TrustLevel="mediumIL">
          <uap5:AppExecutionAlias uap10:Subsystem="console">
            <uap5:ExecutionAlias Alias="hm.exe" />
          </uap5:AppExecutionAlias>
        </uap5:Extension>
      </Extensions>
    </Application>
  </Applications>
  <Capabilities><rescap:Capability Name="runFullTrust" /></Capabilities>
</Package>
"@
$manifestPath = Join-Path $stage 'AppxManifest.xml'
[IO.File]::WriteAllText($manifestPath, $manifest, [Text.UTF8Encoding]::new($false))
Copy-Item -LiteralPath $manifestPath -Destination $savedManifestPath
Write-Host 'Validating and packing the prepared application.' -ForegroundColor Cyan
Invoke-SdkCommand $makeAppx @('pack', '/d', $stage, '/p', $packagePath)
if (-not $Unsigned) {
    $signArguments = @('sign', '/fd', 'SHA256', '/s', 'My', '/sha1', $CertificateThumbprint)
    if ($null -ne $TimestampServer) { $signArguments += @('/tr', $TimestampServer.AbsoluteUri, '/td', 'SHA256') }
    $signArguments += $packagePath
    Write-Host 'Signing with the selected current-user certificate and verifying the package.' -ForegroundColor Cyan
    Invoke-SdkCommand $signTool $signArguments
    Invoke-SdkCommand $signTool @('verify', '/pa', '/all', $packagePath)
}
$hash = (Get-FileHash -LiteralPath $packagePath -Algorithm SHA256).Hash
"$hash  $([IO.Path]::GetFileName($packagePath))" | Set-Content -LiteralPath (Join-Path $outputRoot 'SHA256SUMS.txt') -Encoding utf8NoBOM
[ordered]@{
    packageName = $packageName
    publisher = $packagePublisher
    channel = $Channel
    signed = -not $Unsigned
    version = $Version
    architecture = $Architecture
    executionAlias = 'hm.exe'
    minimumWindowsVersion = $minimumWindowsVersion
    certificateThumbprint = if ($Unsigned) { $null } else { $CertificateThumbprint.ToUpperInvariant() }
    file = [IO.Path]::GetFileName($packagePath)
    sha256 = $hash
} | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $outputRoot 'package.json') -Encoding utf8NoBOM
$ready = $true
Write-Host "MSIX ready: $packagePath" -ForegroundColor Cyan
[pscustomobject]@{ PackagePath = $packagePath; ManifestPath = $savedManifestPath; PackageName = $packageName; Version = $Version; Sha256 = $hash }
}
finally {
    if ($launcherStarted -and (Test-Path -LiteralPath $launcherBuild)) {
        try {
            & dotnet clean $launcherProject --configuration $launcherConfiguration --runtime $launcherRuntime `
                --artifacts-path $launcherBuild "-p:PublishDir=$stage" --verbosity quiet
            if ($LASTEXITCODE -ne 0) { Write-Warning 'HelpMe launcher build cleanup failed.' }
        }
        catch { Write-Warning "HelpMe launcher build cleanup failed: $($_.Exception.Message)" }
    }
    if (Test-Path -LiteralPath $launcherBuild) {
        Assert-NoReparseAncestor $launcherBuild
        if (@(Get-ChildItem -LiteralPath $launcherBuild -Force -Recurse | Where-Object { ($_.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 }).Count) {
            throw "Refusing to clean a launcher build directory containing links: $launcherBuild"
        }
        Remove-Item -LiteralPath $launcherBuild -Recurse -Force
    }
    if (Test-Path -LiteralPath $stage) {
        Assert-NoReparseAncestor $stage
        if (@(Get-ChildItem -LiteralPath $stage -Force -Recurse | Where-Object { ($_.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 }).Count) {
            throw "Refusing to clean a package staging directory containing links: $stage"
        }
        Remove-Item -LiteralPath $stage -Recurse -Force
    }
    if ($outputCreated -and -not $ready -and (Test-Path -LiteralPath $outputRoot)) {
        foreach ($file in @($packagePath, $savedManifestPath, (Join-Path $outputRoot 'SHA256SUMS.txt'), (Join-Path $outputRoot 'package.json'))) {
            if (Test-Path -LiteralPath $file -PathType Leaf) {
                Assert-NoReparseAncestor $file
                Remove-Item -LiteralPath $file -Force
            }
        }
        if (@(Get-ChildItem -LiteralPath $outputRoot -Force).Count -eq 0) {
            Assert-NoReparseAncestor $outputRoot
            Remove-Item -LiteralPath $outputRoot -Force
        }
    }
}
