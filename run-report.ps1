<#
.SYNOPSIS
    Universal Allure Report launch script (checks Java and Allure, and serves the report).
#>

Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "      ALLURE REPORT AUTO-LAUNCHER        " -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan

# 1. Search for test results folder (allure-results)
$resultsDir = Get-ChildItem -Recurse -Filter "allure-results" -Directory -ErrorAction SilentlyContinue | 
              Select-Object -ExpandProperty FullName -First 1

if (-not $resultsDir) {
    Write-Warning "Folder 'allure-results' was not found!"
    $runTests = Read-Host "Do you want to run tests right now? (y/n)"
    if ($runTests -eq 'y' -or $runTests -eq 'Y') {
        Write-Host ">>> Running tests via dotnet test..." -ForegroundColor Yellow
        dotnet test
        $resultsDir = Get-ChildItem -Recurse -Filter "allure-results" -Directory -ErrorAction SilentlyContinue | 
                      Select-Object -ExpandProperty FullName -First 1
        if (-not $resultsDir) {
            Write-Error "Tests finished, but the 'allure-results' folder was not created. Please check [AllureNUnit] in your code."
            exit 1
        }
    } else {
        Write-Host "Launch cancelled." -ForegroundColor Red
        exit 0
    }
}

Write-Host "[OK] Results folder found: $resultsDir" -ForegroundColor Green

# 2. Check for Java and JAVA_HOME
$javaCmd = Get-Command java -ErrorAction SilentlyContinue

if (-not $javaCmd) {
    Write-Host ">>> Java was not found in PATH. Attempting to locate on disk..." -ForegroundColor Yellow
    
    # Search common installation paths for Microsoft JDK, Adoptium, or Oracle
    $possiblePaths = @(
        (Get-ChildItem "C:\Program Files\Microsoft\jdk*" -ErrorAction SilentlyContinue),
        (Get-ChildItem "C:\Program Files\Eclipse Adoptium\*" -ErrorAction SilentlyContinue),
        (Get-ChildItem "C:\Program Files\Java\*" -ErrorAction SilentlyContinue)
    ) | Where-Object { $_ -ne $null } | Select-Object -ExpandProperty FullName -First 1

    if ($possiblePaths) {
        $env:JAVA_HOME = $possiblePaths
        $env:Path = "$possiblePaths\bin;" + $env:Path
        Write-Host "[OK] Java found and configured: $env:JAVA_HOME" -ForegroundColor Green
    } else {
        Write-Warning "Java was not found on this computer."
        $install = Read-Host "Install Microsoft OpenJDK 21 automatically via winget? (y/n)"
        if ($install -eq 'y' -or $install -eq 'Y') {
            Write-Host ">>> Installing Java..." -ForegroundColor Yellow
            winget install Microsoft.OpenJDK.21 --accept-source-agreements --accept-package-agreements
            Write-Host "Java has been installed! Please restart the script." -ForegroundColor Green
            exit 0
        } else {
            Write-Error "Allure requires Java to run. Please install it manually."
            exit 1
        }
    }
} else {
    Write-Host "[OK] Java is active in the system." -ForegroundColor Green
}

# 3. Launch Allure Report
Write-Host ">>> Starting Allure server..." -ForegroundColor Cyan

$allureCmd = Get-Command allure -ErrorAction SilentlyContinue

if ($allureCmd) {
    # If Allure is installed globally (via Scoop/system-wide)
    allure serve "$resultsDir"
} elseif (Get-Command npx -ErrorAction SilentlyContinue) {
    # If not installed globally, but Node.js/npx is available
    Write-Host "Allure CLI was not found globally, launching via npx..." -ForegroundColor Yellow
    npx allure-commandline serve "$resultsDir"
} else {
    Write-Error "Neither Allure CLI nor Node.js/npx was found. Please install Allure via 'scoop install allure'."
    exit 1
}