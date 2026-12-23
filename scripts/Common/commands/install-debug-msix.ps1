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

#Requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+\.\d+$')][string]$Version,
    [ValidateSet('x64', 'arm64')][string]$Architecture = 'x64',
    [ValidatePattern('^[A-Fa-f0-9]{40}$')][string]$CertificateThumbprint,
    [string]$SdkBinDirectory,
    [uri]$TimestampServer
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
if (-not $IsWindows) { throw 'Debug MSIX installation requires Windows.' }
. (Join-Path $PSScriptRoot '..\artifacts.ps1')

function Test-HelpMeRuntimeLibrary {
    param([string]$Path, [uint16]$Machine)
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { return $false }
    try {
        $reader = [IO.BinaryReader]::new([IO.File]::OpenRead($Path))
        try {
            if ($reader.BaseStream.Length -lt 64 -or $reader.ReadUInt16() -ne 0x5A4D) { return $false }
            $reader.BaseStream.Position = 0x3C
            $offset = $reader.ReadInt32()
            if ($offset -lt 64 -or $offset -gt $reader.BaseStream.Length - 6) { return $false }
            $reader.BaseStream.Position = $offset
            return $reader.ReadUInt32() -eq 0x00004550 -and $reader.ReadUInt16() -eq $Machine
        }
        finally { $reader.Dispose() }
    }
    catch [IO.IOException] { return $false }
    catch [UnauthorizedAccessException] { return $false }
}

function Assert-HelpMeRuntime {
    param([ValidateSet('x64', 'arm64')][string]$TargetArchitecture)
    $osArchitecture = [Runtime.InteropServices.RuntimeInformation]::OSArchitecture.ToString()
    if ($osArchitecture -notin @('X64', 'Arm64') -or ($TargetArchitecture -eq 'arm64' -and $osArchitecture -ne 'Arm64')) {
        throw "The HelpMe MSIX targets Windows $TargetArchitecture. Choose a package for this PC ($osArchitecture)."
    }
    $machine = if ($TargetArchitecture -eq 'x64') { 0x8664 } else { 0xAA64 }
    $programFiles = if ($env:ProgramW6432) { $env:ProgramW6432 } else { $env:ProgramFiles }
    $defaultRoot = Join-Path $programFiles 'dotnet'
    if ($osArchitecture -eq 'Arm64' -and $TargetArchitecture -eq 'x64') { $defaultRoot = Join-Path $defaultRoot 'x64' }
    $registeredRoot = $null
    try {
        $registry = [Microsoft.Win32.RegistryKey]::OpenBaseKey('LocalMachine', 'Registry64')
        try {
            $key = $registry.OpenSubKey("SOFTWARE\dotnet\Setup\InstalledVersions\$TargetArchitecture")
            try { if ($key) { $registeredRoot = $key.GetValue('InstallLocation') } }
            finally { if ($key) { $key.Dispose() } }
        }
        finally { $registry.Dispose() }
    }
    catch [UnauthorizedAccessException] { }
    catch [System.Security.SecurityException] { }
    $roots = @([Environment]::GetEnvironmentVariable("DOTNET_ROOT_$($TargetArchitecture.ToUpperInvariant())"),
        $env:DOTNET_ROOT, $registeredRoot, $defaultRoot)
    foreach ($root in $roots) {
        if (-not $root -or -not [IO.Path]::IsPathFullyQualified($root)) { continue }
        $fxr = Join-Path $root 'host/fxr'
        if (-not (Test-Path -LiteralPath $fxr -PathType Container)) { continue }
        $hostLibrary = Get-ChildItem -LiteralPath $fxr -Directory |
            Where-Object { Test-HelpMeRuntimeLibrary (Join-Path $_.FullName 'hostfxr.dll') $machine } |
            Select-Object -First 1
        if (-not $hostLibrary) { continue }
        $framework = Join-Path $root 'shared/Microsoft.NETCore.App'
        if (Test-Path -LiteralPath $framework -PathType Container) {
            foreach ($directory in Get-ChildItem -LiteralPath $framework -Directory) {
                if ($directory.Name -match '^10\.\d+\.\d+$' -and
                    (Test-HelpMeRuntimeLibrary (Join-Path $directory.FullName 'coreclr.dll') $machine) -and
                    (Test-Path -LiteralPath (Join-Path $directory.FullName 'hostpolicy.dll') -PathType Leaf) -and
                    (Test-Path -LiteralPath (Join-Path $directory.FullName 'Microsoft.NETCore.App.deps.json') -PathType Leaf)) { return }
            }
        }
        break
    }
    throw "HelpMe requires Microsoft .NET Runtime 10 for Windows $TargetArchitecture. Install it from https://dotnet.microsoft.com/download/dotnet/10.0 and run setup again."
}

$components = @($Version.Split('.') | ForEach-Object { [int]$_ })
if (@($components | Where-Object { $_ -gt 65535 }).Count -gt 0 -or @($components | Where-Object { $_ -ne 0 }).Count -eq 0) {
    throw 'Choose a nonzero four-part MSIX version with each component at most 65535.'
}
$packageName = 'UmbertoGiacobbiDotBiz.HelpMe'
$officialThumbprint = [Environment]::GetEnvironmentVariable('VIBEWARE_RELEASE_CERTIFICATE_THUMBPRINT', 'Process')
if ($officialThumbprint -notmatch '^[A-Fa-f0-9]{40}$') {
    throw 'Set VIBEWARE_RELEASE_CERTIFICATE_THUMBPRINT to the official Certum certificate thumbprint.'
}
if ([string]::IsNullOrWhiteSpace($CertificateThumbprint)) {
    $CertificateThumbprint = $officialThumbprint
}
if ($CertificateThumbprint -ine $officialThumbprint) {
    throw 'HelpMe Debug packaging requires the configured official Certum certificate.'
}
$certificate = Get-Item -LiteralPath "Cert:\CurrentUser\My\$CertificateThumbprint" -ErrorAction Stop
if ($certificate.Issuer -notmatch 'Certum' -or -not $certificate.HasPrivateKey -or -not $certificate.Verify() -or
    @($certificate.EnhancedKeyUsageList | Where-Object { $_.ObjectId -eq '1.3.6.1.5.5.7.3.3' }).Count -eq 0) {
    throw 'The official Certum certificate must be trusted and usable for code signing with its private key.'
}
$publisher = $certificate.Subject
$installed = @(Get-AppxPackage -Name $packageName | Where-Object { $_.Publisher -ceq $publisher })
if ($installed.Count -gt 1) { throw 'More than one current-user HelpMe package was found for this publisher.' }

$repositoryRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..\..'))
$runtime = "win-$Architecture"
$invocationId = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0, 8)
$publishDirectory = Join-Path $repositoryRoot "artifacts\publish\debug-msix\$Version\$Architecture\$invocationId"
$packageDirectory = Join-Path $repositoryRoot "artifacts\msix\debug\$Version\$Architecture\$invocationId"
$project = Join-Path $repositoryRoot 'HelpMe\HelpMe.csproj'
$publishStarted = $false

try {
    $publishStarted = $true
    & dotnet publish $project --configuration Debug --runtime $runtime --self-contained false `
        -p:PublishSingleFile=false -p:RollForward=LatestMinor --output $publishDirectory
    if ($LASTEXITCODE -ne 0) { throw 'HelpMe Debug publish failed.' }

    & (Join-Path $PSScriptRoot 'export-third-party-notices.ps1') -Runtime $runtime -OutputDirectory $publishDirectory
    $packageArguments = @{
        PublishDirectory = $publishDirectory
        OutputDirectory = $packageDirectory
        Architecture = $Architecture
        Channel = 'Debug'
        Version = $Version
        CertificateThumbprint = $certificate.Thumbprint
    }
    if ($SdkBinDirectory) { $packageArguments.SdkBinDirectory = $SdkBinDirectory }
    if ($TimestampServer) { $packageArguments.TimestampServer = $TimestampServer }
    & (Join-Path $PSScriptRoot 'package-msix.ps1') @packageArguments

    $packagePath = Join-Path $packageDirectory "HelpMe-$Version-$runtime.msix"
    if (-not (Test-Path -LiteralPath $packagePath -PathType Leaf)) {
        throw 'Debug MSIX packaging did not produce the requested package.'
    }
    Assert-HelpMeRuntime -TargetArchitecture $Architecture
    Add-AppxPackage -Path $packagePath -ForceUpdateFromAnyVersion -ForceApplicationShutdown -ErrorAction Stop

    $registered = Get-AppxPackage -Name $packageName | Where-Object { $_.Publisher -ceq $publisher }
    if ($null -eq $registered -or [version]$registered.Version -ne [version]$Version -or
        $registered.Status -ne 'Ok' -or $registered.Architecture.ToString() -ine $Architecture) {
        throw "The installed HelpMe package did not report version $Version, $Architecture, and Ok status."
    }
    Write-Output "Installed HelpMe Debug MSIX $Version ($Architecture): $packagePath"
}
finally {
    if ($publishStarted) {
        try {
            & dotnet clean $project --configuration Debug --runtime $runtime "-p:PublishDir=$publishDirectory" --verbosity quiet
            if ($LASTEXITCODE -ne 0) { Write-Warning 'HelpMe Debug build cleanup failed.' }
        }
        catch { Write-Warning "HelpMe Debug build cleanup failed: $($_.Exception.Message)" }
    }
    if (Test-Path -LiteralPath $publishDirectory) { Remove-HelpMeArtifactPath $publishDirectory }
}
