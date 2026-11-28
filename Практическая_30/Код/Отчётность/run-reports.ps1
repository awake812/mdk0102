$ErrorActionPreference = "Stop"

# Скрипт запускается из папки с комплектом практических.
# Он сам определяет корень комплекта относительно своего расположения.
$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..\..\..")
Push-Location $repoRoot
try {
    dotnet test src/MDK0102.sln -c Release `
        --logger "trx;LogFileName=results.trx" `
        --results-directory TestResults

    dotnet test src/LibraryTests/LibraryTests.csproj -c Release `
        --collect:"XPlat Code Coverage" `
        --results-directory TestResults/Coverage

    if (-not (Get-Command reportgenerator -ErrorAction SilentlyContinue)) {
        dotnet tool install --global dotnet-reportgenerator-globaltool
        $env:PATH += ";$env:USERPROFILE\.dotnet\tools"
    }

    reportgenerator `
        -reports:"TestResults/Coverage/**/coverage.cobertura.xml" `
        -targetdir:"coveragereport" `
        -reporttypes:"Html;TextSummary"

    Write-Host "TRX: TestResults/"
    Write-Host "Coverage HTML: coveragereport/index.html"
    Write-Host "Coverage summary: coveragereport/Summary.txt"
}
finally {
    Pop-Location
}
