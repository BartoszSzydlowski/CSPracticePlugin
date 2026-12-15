<#
.SYNOPSIS
Builds, tests and packages the plugin the same way the GitHub release does.

.DESCRIPTION
The zip lands in artifacts\CSPracticePlugin.zip. The version is not read or
checked here: the release workflow does that and names the release zip.

.PARAMETER SkipTests
Build and package without running the tests.

.EXAMPLE
.\build.ps1
.\build.ps1 -SkipTests
#>
[CmdletBinding()]
param(
	[switch]$SkipTests
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$configuration = 'Release'
$root = $PSScriptRoot
$artifacts = Join-Path $root 'artifacts'

function Invoke-DotNet {
	& dotnet @args
	if ($LASTEXITCODE -ne 0) {
		throw "dotnet $($args[0]) failed with exit code $LASTEXITCODE."
	}
}

Push-Location $root
try {
	Write-Host "==> Building CSPracticePlugin ($configuration)"
	Invoke-DotNet restore CSPracticePlugin.sln
	Invoke-DotNet build CSPracticePlugin.sln --configuration $configuration --no-restore

	if ($SkipTests) {
		Write-Host '==> Skipping tests'
	}
	else {
		Write-Host '==> Testing'
		Invoke-DotNet test --solution CSPracticePlugin.sln --configuration $configuration --no-build
	}

	Write-Host '==> Packaging'
	$output = Join-Path $root "CSPracticePlugin/bin/$configuration/net10.0"
	$stage = Join-Path $artifacts 'package'
	$pluginDir = Join-Path $stage 'addons/counterstrikesharp/plugins/CSPracticePlugin'
	$zip = Join-Path $artifacts 'CSPracticePlugin.zip'

	if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
	if (Test-Path $zip) { Remove-Item $zip -Force }
	New-Item -ItemType Directory -Path $pluginDir -Force | Out-Null

	Copy-Item (Join-Path $output 'CSPracticePlugin.dll') $pluginDir
	$pdb = Join-Path $output 'CSPracticePlugin.pdb'
	if (Test-Path $pdb) { Copy-Item $pdb $pluginDir }

	# Entry names are written with '/' by hand: Windows PowerShell 5.1 can write '\'
	# (Compress-Archive, older ZipFile), which breaks the paths on a Linux server.
	Add-Type -AssemblyName System.IO.Compression
	Add-Type -AssemblyName System.IO.Compression.FileSystem
	$stageFull = [System.IO.Path]::GetFullPath($stage).TrimEnd('\', '/')
	$archive = [System.IO.Compression.ZipFile]::Open($zip, [System.IO.Compression.ZipArchiveMode]::Create)
	try {
		foreach ($file in Get-ChildItem $stageFull -Recurse -File) {
			$entryName = $file.FullName.Substring($stageFull.Length + 1).Replace('\', '/')
			[System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $file.FullName, $entryName) | Out-Null
		}
	}
	finally {
		$archive.Dispose()
	}
	Remove-Item $stage -Recurse -Force

	Write-Host "==> Done: $zip"
}
finally {
	Pop-Location
}
