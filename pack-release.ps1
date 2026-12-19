# Builds the mod and packs dist\HarvestTweaks-v<version>.zip (Mods\HarvestTweaks.dll inside).
$ErrorActionPreference = "Stop"
$Version = [regex]::Match((Get-Content "$PSScriptRoot\Core.cs" -Raw), 'Version = "([^"]+)"').Groups[1].Value
$Stage = "$PSScriptRoot\dist\stage"
$Zip = "$PSScriptRoot\dist\HarvestTweaks-v$Version.zip"

dotnet build "$PSScriptRoot\HarvestTweaks.csproj" -c Release --nologo
if ($LASTEXITCODE) { throw "Build failed" }

Remove-Item -Recurse -Force $Stage -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force "$Stage\Mods" | Out-Null
Copy-Item "$PSScriptRoot\bin\Release\net6.0\HarvestTweaks.dll" "$Stage\Mods"
Compress-Archive -Path "$Stage\Mods" -DestinationPath $Zip -Force
Remove-Item -Recurse -Force $Stage
Write-Host "Release package: $Zip" -ForegroundColor Green
