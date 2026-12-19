$ErrorActionPreference = 'Stop'
dotnet restore
dotnet publish .\Win11SmartDiskManager.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o .\publish
Write-Host "发布完成：$PSScriptRoot\publish\Win11SmartDiskManager.exe" -ForegroundColor Green
