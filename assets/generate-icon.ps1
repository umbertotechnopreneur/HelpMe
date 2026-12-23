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
  Rebuild the HelpMe Windows icon from the Little CLI Helper master artwork.
.DESCRIPTION
  Uses Windows System.Drawing and the checked-in PNG master.
  Writes PNG-backed ICO frames at 16, 24, 32, 48, 64, 128, and 256 pixels.
  Preserves the transparent corners in each frame.
  Optional PNG previews must stay in the repository's ignored artifacts directory.
#>
[CmdletBinding()]
param([string]$PreviewDirectory)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
if (-not $IsWindows) { throw 'Icon generation requires Windows System.Drawing.' }
Add-Type -AssemblyName System.Drawing

$repositoryRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$previewRoot = $null
if (-not [string]::IsNullOrWhiteSpace($PreviewDirectory)) {
    $previewRoot = [IO.Path]::GetFullPath($PreviewDirectory, $repositoryRoot)
    $artifactsRoot = [IO.Path]::GetFullPath((Join-Path $repositoryRoot 'artifacts'))
    if (-not $previewRoot.StartsWith($artifactsRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) {
        throw 'PNG previews must be placed below the ignored artifacts directory.'
    }
    for ($candidate = $previewRoot; -not [string]::IsNullOrEmpty($candidate); $candidate = [IO.Path]::GetDirectoryName($candidate)) {
        if ((Test-Path -LiteralPath $candidate) -and
            ((Get-Item -LiteralPath $candidate -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0) {
            throw 'Preview output cannot pass through a link or junction.'
        }
    }
    New-Item -ItemType Directory -Path $previewRoot -Force | Out-Null
}

function New-IconFrame {
    param(
        [Parameter(Mandatory)][Drawing.Bitmap]$Master,
        [Parameter(Mandatory)][int]$Size
    )
    $bitmap = [Drawing.Bitmap]::new($Size, $Size, [Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $output = [Drawing.Graphics]::FromImage($bitmap)
    $stream = [IO.MemoryStream]::new()
    try {
        $output.CompositingMode = [Drawing.Drawing2D.CompositingMode]::SourceCopy
        $output.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
        $output.PixelOffsetMode = [Drawing.Drawing2D.PixelOffsetMode]::HighQuality
        $output.DrawImage($Master, [Drawing.Rectangle]::new(0, 0, $Size, $Size))
        $bitmap.Save($stream, [Drawing.Imaging.ImageFormat]::Png)
        return ,$stream.ToArray()
    }
    finally {
        $stream.Dispose()
        $output.Dispose()
        $bitmap.Dispose()
    }
}

$sizes = @(16, 24, 32, 48, 64, 128, 256)
$frames = [Collections.Generic.List[byte[]]]::new()
$master = [Drawing.Bitmap]::new((Join-Path $PSScriptRoot 'little-cli-helper-icon.png'))
try {
    if ($master.Width -ne $master.Height -or $master.Width -lt 256) {
        throw 'The icon master must be a square PNG with sides of at least 256 pixels.'
    }
    foreach ($size in $sizes) {
        $frame = New-IconFrame -Master $master -Size $size
        $frames.Add($frame)
        if ($null -ne $previewRoot) { [IO.File]::WriteAllBytes((Join-Path $previewRoot "HelpMe-$size.png"), $frame) }
    }
}
finally { $master.Dispose() }

$iconPath = Join-Path $PSScriptRoot 'HelpMe.ico'
$iconStream = [IO.MemoryStream]::new()
$writer = [IO.BinaryWriter]::new($iconStream)
try {
    $writer.Write([uint16]0)
    $writer.Write([uint16]1)
    $writer.Write([uint16]$sizes.Count)
    $offset = 6 + (16 * $sizes.Count)
    for ($index = 0; $index -lt $sizes.Count; $index++) {
        # ICO stores 256-pixel dimensions as zero; every frame contains a complete PNG.
        $dimension = if ($sizes[$index] -eq 256) { 0 } else { $sizes[$index] }
        $writer.Write([byte]$dimension)
        $writer.Write([byte]$dimension)
        $writer.Write([byte]0)
        $writer.Write([byte]0)
        $writer.Write([uint16]1)
        $writer.Write([uint16]32)
        $writer.Write([uint32]$frames[$index].Length)
        $writer.Write([uint32]$offset)
        $offset += $frames[$index].Length
    }
    foreach ($frame in $frames) { $writer.Write($frame) }
    $writer.Flush()
    [IO.File]::WriteAllBytes($iconPath, $iconStream.ToArray())
}
finally { $writer.Dispose() }
Write-Host "Created assets/HelpMe.ico with $($sizes.Count) resolutions."
