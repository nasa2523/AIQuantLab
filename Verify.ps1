param(
    [switch]$Bootstrap
)

$ErrorActionPreference = "Stop"

function Invoke-LabDotnet {
    & dotnet @args

    if ($LASTEXITCODE -ne 0) {
        throw "dotnet failed with exit code $LASTEXITCODE"
    }
}

Push-Location $PSScriptRoot

try {
    $solution = "AIQuantLab.sln"

    $desktop = "src\AIQuantLab.Desktop\AIQuantLab.Desktop.csproj"

    $tests = "tests\AIQuantLab.Tests\AIQuantLab.Tests.csproj"

    $publish = Join-Path $PSScriptRoot "artifacts\publish"

    $testOutput = Join-Path $PSScriptRoot "artifacts\tests"

    Write-Host "[1/5] Restoring packages" -ForegroundColor Cyan

    if ($Bootstrap) {
        Invoke-LabDotnet restore $solution --use-lock-file
    }
    else {
        Invoke-LabDotnet restore $solution --locked-mode
    }

    Write-Host "[2/5] Building solution" -ForegroundColor Cyan

    Invoke-LabDotnet build $solution `
        --configuration Release `
        --no-restore

    Write-Host "[3/5] Running automated tests" -ForegroundColor Cyan

    Invoke-LabDotnet test $tests `
        --configuration Release `
        --no-build `
        --no-restore `
        --logger "trx;LogFileName=AIQuantLab.trx" `
        --results-directory $testOutput

    Write-Host "[4/5] Publishing Windows application" -ForegroundColor Cyan

    Invoke-LabDotnet publish $desktop `
        --configuration Release `
        --runtime win-x64 `
        --self-contained true `
        --no-restore `
        --output $publish

    $exe = Join-Path $publish "AIQuantLab.exe"

    if (-not (Test-Path $exe)) {
        throw "Published executable was not found."
    }

    $runtime = Join-Path $publish "coreclr.dll"

    if (-not (Test-Path $runtime)) {
        throw "Self-contained runtime file was not found."
    }

    Write-Host "[5/5] Running WPF startup test" -ForegroundColor Cyan

    $testId = [guid]::NewGuid().ToString("N")

    $smokeRoot = Join-Path `
        ([System.IO.Path]::GetTempPath()) `
        "AIQuantLab-Smoke-$testId"

    $process = Start-Process `
        -FilePath $exe `
        -ArgumentList @("--smoke-test", $testId) `
        -PassThru

    if (-not $process.WaitForExit(30000)) {
        $process.Kill()
        $process.WaitForExit()

        throw "Startup test exceeded 30 seconds."
    }

    if ($process.ExitCode -ne 0) {
        throw "Startup test failed. Exit code $($process.ExitCode). Logs $smokeRoot"
    }

    $config = Join-Path $smokeRoot "config\appsettings.json"

    if (-not (Test-Path $config)) {
        throw "Startup test did not create configuration."
    }

    $logs = @(
        Get-ChildItem `
            -Path (Join-Path $smokeRoot "logs") `
            -Filter "*.jsonl"
    )

    if ($logs.Count -eq 0) {
        throw "Startup test did not create a log."
    }

    $events = @(
        foreach ($log in $logs) {
            Get-Content -LiteralPath $log.FullName |
                ForEach-Object {
                    $_ | ConvertFrom-Json
                }
        }
    )

    $opened = @(
        $events | Where-Object {
            $_.Event -eq "WorkspaceOpened"
        }
    )

    if ($opened.Count -lt 1) {
        throw "WorkspaceOpened event was not found."
    }

    Remove-Item `
        -LiteralPath $smokeRoot `
        -Recurse `
        -Force

    Write-Host ""
    Write-Host "Verification completed successfully." -ForegroundColor Green
    Write-Host "Executable $exe"
    Write-Host "Test report $testOutput\AIQuantLab.trx"
}
finally {
    Pop-Location
}
