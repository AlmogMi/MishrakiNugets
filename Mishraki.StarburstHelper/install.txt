# -----------------------------------------------------------------------------
#  install.ps1  (NuGet - runs automatically on Install-Package)
#  Part A : Inject appSettings into web.config / app.config
#  Part B : Launch elevated Setup-Starburst.ps1 on first install
# -----------------------------------------------------------------------------

param($installPath, $toolsPath, $package, $project)

# -- Helper functions ---------------------------------------------------------

function Write-NuGet-OK   { param($msg) Write-Host "[StarburstHelper] OK   $msg" -ForegroundColor Green }
function Write-NuGet-Warn { param($msg) Write-Host "[StarburstHelper] WARN $msg" -ForegroundColor Yellow }
function Write-NuGet-Info { param($msg) Write-Host "[StarburstHelper] INFO $msg" -ForegroundColor Gray }
function Write-NuGet-Fail { param($msg) Write-Host "[StarburstHelper] FAIL $msg" -ForegroundColor Red }

# =============================================================================
#  PART A -- Inject appSettings into web.config / app.config
# =============================================================================

$keysToInject = [ordered]@{
    "StarburstEnvironment" = "Test"
    "StarburstUseDSN"      = "true"
    "StarburstCatalog"     = "hive"
    "StarburstSchema"      = "default"
}

function Find-ConfigFile {
    param($projectItems)
    foreach ($item in $projectItems) {
        if ($item.Name -ieq "web.config" -or $item.Name -ieq "app.config") {
            return $item.Properties.Item("FullPath").Value
        }
        if ($item.ProjectItems -and $item.ProjectItems.Count -gt 0) {
            $found = Find-ConfigFile -projectItems $item.ProjectItems
            if ($found) { return $found }
        }
    }
    return $null
}

$configPath = Find-ConfigFile -projectItems $project.ProjectItems

if (-not $configPath) {
    Write-NuGet-Warn "No app.config or web.config found in project '$($project.Name)'."
    Write-NuGet-Info "Add the following block to your config file manually:"
    Write-Host ""
    Write-Host "  <appSettings>" -ForegroundColor Yellow
    Write-Host "    <add key=""StarburstEnvironment"" value=""Test"" />" -ForegroundColor Yellow
    Write-Host "    <add key=""StarburstUseDSN""      value=""true"" />" -ForegroundColor Yellow
    Write-Host "    <add key=""StarburstCatalog""     value=""hive"" />" -ForegroundColor Yellow
    Write-Host "    <add key=""StarburstSchema""      value=""default"" />" -ForegroundColor Yellow
    Write-Host "  </appSettings>" -ForegroundColor Yellow
    Write-Host ""
} else {
    Write-NuGet-Info "Config file found: $configPath"
    [xml]$xml = Get-Content -Path $configPath -Encoding UTF8
    if (-not $xml.configuration) {
        Write-NuGet-Warn "Config file has no <configuration> root - skipping injection."
    } else {
        $appSettings = $xml.configuration.appSettings
        if (-not $appSettings) {
            Write-NuGet-Info "<appSettings> not found - creating it."
            $appSettings = $xml.CreateElement("appSettings")
            $xml.configuration.AppendChild($appSettings) | Out-Null
        }
        $addedCount   = 0
        $skippedCount = 0
        foreach ($key in $keysToInject.Keys) {
            $existing = $appSettings.SelectSingleNode("add[@key='$key']")
            if ($existing) {
                Write-NuGet-Info "Key '$key' already exists ('$($existing.value)') - skipped."
                $skippedCount++
            } else {
                $el = $xml.CreateElement("add")
                $el.SetAttribute("key",   $key)
                $el.SetAttribute("value", $keysToInject[$key])
                $appSettings.AppendChild($el) | Out-Null
                Write-NuGet-OK "Added '$key' = '$($keysToInject[$key])'"
                $addedCount++
            }
        }
        $xml.Save($configPath)
        Write-Host ""
        if ($addedCount   -gt 0) { Write-NuGet-OK   "$addedCount key(s) injected into $configPath" }
        if ($skippedCount -gt 0) { Write-NuGet-Info "$skippedCount key(s) already existed - skipped." }
    }
}

# =============================================================================
#  PART B -- DSN + env var check, then elevated setup if needed
# =============================================================================

# -- Team defaults (hardcoded) ------------------------------------------------

$DEFAULT_TEST_HOST = "itci-starburst-01"
$DEFAULT_TEST_PORT = "8443"
$DEFAULT_PROD_HOST = "starburst-starburst.apps.itc-ocp-mdp.maman.iai"
$DEFAULT_PROD_PORT = "443"
$DEFAULT_USERNAME  = "appavi_bi"
$DEFAULT_PASSWORD  = "Doklandosatfor56!"

# -- Optional override params (leave all empty to use defaults) ---------------

$TestHost = ""
$TestPort = ""
$ProdHost = ""
$ProdPort = ""
$Username = ""
$Password = ""

# -- Validation: all-or-nothing -----------------------------------------------

$providedCount = @($TestHost,$TestPort,$ProdHost,$ProdPort,$Username,$Password) |
    Where-Object { $_ -ne $null -and $_.Trim() -ne "" } |
    Measure-Object | Select-Object -ExpandProperty Count

if ($providedCount -eq 0) {
    Write-NuGet-Info "No overrides provided - using team defaults."
    $finalTestHost = $DEFAULT_TEST_HOST
    $finalTestPort = $DEFAULT_TEST_PORT
    $finalProdHost = $DEFAULT_PROD_HOST
    $finalProdPort = $DEFAULT_PROD_PORT
    $finalUsername = $DEFAULT_USERNAME
    $finalPassword = $DEFAULT_PASSWORD
} elseif ($providedCount -eq 6) {
    Write-NuGet-Info "All 6 override values provided - using custom configuration."
    $finalTestHost = $TestHost
    $finalTestPort = $TestPort
    $finalProdHost = $ProdHost
    $finalProdPort = $ProdPort
    $finalUsername = $Username
    $finalPassword = $Password
} else {
    Write-NuGet-Fail "Partial overrides detected ($providedCount of 6 params set)."
    Write-NuGet-Info "Provide ALL 6 params (TestHost,TestPort,ProdHost,ProdPort,Username,Password) or NONE."
    return
}

# -- Check if already fully configured ----------------------------------------

$dsnTestOK = Test-Path "HKLM:\SOFTWARE\ODBC\ODBC.INI\Starburst_avi_test"
$dsnProdOK = Test-Path "HKLM:\SOFTWARE\ODBC\ODBC.INI\Starburst_avi_prod"
$envUserOK = -not [string]::IsNullOrWhiteSpace([System.Environment]::GetEnvironmentVariable("STARBURST_USERNAME","Machine"))
$envPassOK = -not [string]::IsNullOrWhiteSpace([System.Environment]::GetEnvironmentVariable("STARBURST_PASSWORD","Machine"))

if ($dsnTestOK -and $dsnProdOK -and $envUserOK -and $envPassOK) {
    Write-NuGet-OK "Machine already configured (DSNs + env vars exist) - skipping setup."
    Write-NuGet-Info "To reconfigure: remove DSNs from ODBC Administrator, unset env vars, then re-install."
    return
}

Write-NuGet-Info "First-time setup detected - launching elevated setup window..."

# -- Locate Setup-Starburst.ps1 and launch elevated ---------------------------

$setupScriptPath = Join-Path $toolsPath "Setup-Starburst.ps1"

if (-not (Test-Path $setupScriptPath)) {
    Write-NuGet-Fail "Setup-Starburst.ps1 not found at: $setupScriptPath"
    Write-NuGet-Info "Run it manually from the tools folder as Administrator."
    return
}

$argList = "-NoProfile -ExecutionPolicy Bypass -File `"$setupScriptPath`" -TestHost `"$finalTestHost`" -TestPort `"$finalTestPort`" -ProdHost `"$finalProdHost`" -ProdPort `"$finalProdPort`" -Username `"$finalUsername`" -Password `"$finalPassword`""

Write-NuGet-Info "Requesting administrator privileges (UAC prompt)..."
Start-Process powershell.exe -Verb RunAs -Wait -ArgumentList $argList

Write-NuGet-Info "Elevated window closed."
Write-NuGet-Info "If UAC was accepted: DSNs and env vars are now configured."
Write-NuGet-Info "Restart Visual Studio to pick up the new environment variables."
Write-Host ""
