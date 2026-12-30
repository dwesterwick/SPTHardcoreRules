param (
    [string]$modName,
    [string]$configuration,
    [string]$sptInstallPath
)

Write-Host ('Copying server files for {0}...' -f $modName)

Set-Location $PSScriptRoot

$destinationAbsolute = Join-Path $sptInstallPath ('SPT_Runtime\user\mods\{0}\' -f $modName)
$serverLibraryAbsolute = Join-Path $PSScriptRoot ('bin\{0}\{1}-Server\{1}-Server.dll' -f $configuration, $modName)

try
{
    if (!(Test-Path -PathType Container $destinationAbsolute))
    {
        New-Item -Path $destinationAbsolute -ItemType Directory | Out-Null
    }

    Copy-Item -Path $serverLibraryAbsolute -Destination $destinationAbsolute -errorAction stop | Out-Null

    # Keep config files that have already been changed
    foreach ($configFile in 'config.json', 'translations.json')
    {
        if (!(Test-Path (Join-Path $destinationAbsolute $configFile)))
        {
            Copy-Item -Path (Join-Path $PSScriptRoot ('..\Shared\Config\{0}' -f $configFile)) -Destination $destinationAbsolute -errorAction stop | Out-Null
        }
    }
}
catch
{
    Write-Error ('Could not copy file {0} to {1}: {2}' -f $serverLibraryAbsolute, $destinationAbsolute, $_.Exception.Message)
    exit 1
}

Write-Host ('Copying server files for {0}...done.' -f $modName)