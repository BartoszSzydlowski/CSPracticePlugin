<#
.SYNOPSIS
Builds, tests and packages the plugin the same way the GitHub release does.

.DESCRIPTION
The zip lands in artifacts\CSPracticePlugin-v<version>.zip, where <version>
is ModuleVersion in CSPracticePlugin\MainPlugin.cs.

.PARAMETER SkipTests
Build and package without running the tests.

.PARAMETER PrintVersion
Print ModuleVersion from MainPlugin.cs and exit.

.EXAMPLE
.\build.ps1
.\build.ps1 -SkipTests
#>
[CmdletBinding()]
param(
	[switch]$SkipTests,
	[switch]$PrintVersion
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$configuration = 'Release'
$root = $PSScriptRoot
$mainPlugin = Join-Path $root 'CSPracticePlugin/MainPlugin.cs'
$artifacts = Join-Path $root 'artifacts'

function Invoke-DotNet {
	& dotnet @args
	if ($LASTEXITCODE -ne 0) {
		throw "dotnet $($args[0]) failed with exit code $LASTEXITCODE."
	}
}

function Read-ModuleVersion {
	$found = @(Select-String -Path $mainPlugin -Pattern 'ModuleVersion\s*=>\s*"([^"]+)"')
	if ($found.Count -ne 1) {
		throw "Expected exactly one 'ModuleVersion => `"x.y.z`"' in $mainPlugin."
	}

	$version = $found[0].Matches[0].Groups[1].Value
	if ($version -cnotmatch '^[0-9]+\.[0-9]+\.[0-9]+(-[0-9A-Za-z.-]+)?$') {
		throw "ModuleVersion '$version' in $mainPlugin is not a version like 1.2.3 or 1.2.3-beta."
	}
	return $version
}

$version = Read-ModuleVersion

if ($PrintVersion) {
	Write-Output $version
	return
}

Push-Location $root
try {
	Write-Host "==> Building CSPracticePlugin $version ($configuration)"
	Invoke-DotNet restore CSPracticePlugin.sln
	Invoke-DotNet build CSPracticePlugin.sln --configuration $configuration --no-restore

	if ($SkipTests) {
		Write-Host '==> Skipping tests'
	}
	else {
		Write-Host '==> Testing'
		Invoke-DotNet test CSPracticePlugin.sln --configuration $configuration --no-build
	}

	Write-Host '==> Packaging'
	$output = Join-Path $root "CSPracticePlugin/bin/$configuration/net8.0"
	$stage = Join-Path $artifacts 'package'
	$pluginDir = Join-Path $stage 'addons/counterstrikesharp/plugins/CSPracticePlugin'
	$zip = Join-Path $artifacts "CSPracticePlugin-v$version.zip"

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
