$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
Push-Location -LiteralPath $projectRoot
try {
    $verificationCode = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'VerifyEnemySlow.csx') -Raw
    $response = unity command eval --caller plugin --skill unity-cli --code $verificationCode --timeout 30 --format json | ConvertFrom-Json
    if (-not $response.success -or -not $response.data.result.success) {
        throw ($response | ConvertTo-Json -Depth 10)
    }
    $response.data.result.result | ConvertTo-Json -Depth 5
}
finally {
    Pop-Location
}
