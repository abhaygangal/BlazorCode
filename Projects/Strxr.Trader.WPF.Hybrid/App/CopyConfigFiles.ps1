param (
    [string]$BuildConfiguration
)
try {
Write-Host "Starting script for copying settings files with build configuration: $BuildConfiguration"
$envFolder = ""
switch ($BuildConfiguration) {
    "Debug" { $envFolder = "Development" }
    "Release" { $envFolder = "Production" }
    "Staging" { $envFolder = "Staging" }
    default { Write-Host "Unknown build configuration in setting files copy script"; exit 1 }
}

$sourcePath = Join-Path -Path "Config" -ChildPath $envFolder
$destinationPath = "bin\$BuildConfiguration\net8.0-windows"

# Ensure destination directory exists
if (!(Test-Path -Path $destinationPath)) {
    New-Item -ItemType Directory -Force -Path $destinationPath
}

# Copy files
Copy-Item -Path "$sourcePath\*" -Destination $destinationPath -Recurse -Force

Write-Host "Copied configuration files from $sourcePath to $destinationPath"
}
catch {
    Write-Host "An error occurred while executing settings file copy script: $_"
    exit 1
}