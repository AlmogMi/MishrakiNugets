# ─────────────────────────────────────────────────────────────────────────────
#  StarburstSetup.ps1
#  Run ONCE per machine (by admin/dev) to:
#    1. Create System DSNs for Starburst (Test + Prod)
#    2. Set Machine-level environment variables for the helper
#
#  Usage:
#    .\StarburstSetup.ps1 -TestHost "itci-starburst-01"  -TestPort 8443 `
#                         -ProdHost "starburst-starburst.apps.itc-ocp-mdp.maman.iai" -ProdPort 443 `
#                         -Username "appavi_bi" -Password "yourpassword"
# ─────────────────────────────────────────────────────────────────────────────

param (
    [Parameter(Mandatory = $true)]
    [string]$TestHost,

    [Parameter(Mandatory = $true)]
    [int]$TestPort,

    [Parameter(Mandatory = $true)]
    [string]$ProdHost,

    [Parameter(Mandatory = $true)]
    [int]$ProdPort,

    [Parameter(Mandatory = $true)]
    [string]$Username,

    [Parameter(Mandatory = $true)]
    [string]$Password
)

# ── Helpers ───────────────────────────────────────────────────────────────────

function Write-Step   { param($msg) Write-Host "`n[StarburstSetup] ── $msg" -ForegroundColor Cyan }
function Write-OK     { param($msg) Write-Host "[StarburstSetup] ✅ $msg" -ForegroundColor Green }
function Write-Warn   { param($msg) Write-Host "[StarburstSetup] ⚠️  $msg" -ForegroundColor Yellow }
function Write-Fail   { param($msg) Write-Host "[StarburstSetup] ❌ $msg" -ForegroundColor Red }
function Write-Info   { param($msg) Write-Host "[StarburstSetup]    $msg" -ForegroundColor Gray }

# ── Admin check ───────────────────────────────────────────────────────────────

$isAdmin = ([Security.Principal.WindowsPrincipal] `
            [Security.Principal.WindowsIdentity]::GetCurrent() `
           ).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)

if (-not $isAdmin) {
    Write-Fail "This script must be run as Administrator."
    Write-Info  "Right-click PowerShell → 'Run as Administrator', then re-run the script."
    exit 1
}

# ── Hardcoded constants ───────────────────────────────────────────────────────

$DRIVER_NAME   = "Starburst ODBC Driver"
$AUTH_TYPE     = "LDAP Authentication"
$ODBC_INI      = "HKLM:\SOFTWARE\ODBC\ODBC.INI"
$DATA_SOURCES  = "$ODBC_INI\ODBC Data Sources"

$ENV_USERNAME_KEY = "STARBURST_USERNAME"
$ENV_PASSWORD_KEY = "STARBURST_PASSWORD"

# DSN definitions — name is fixed, connection details come from params
$DSNs = @(
    @{
        Name = "Starburst_avi_test"
        Host = $TestHost
        Port = $TestPort
    },
    @{
        Name = "Starburst_avi_prod"
        Host = $ProdHost
        Port = $ProdPort
    }
)

$summary = @{ Created = @(); Skipped = @(); Failed = @() }

# ═════════════════════════════════════════════════════════════════════════════
#  STEP 1 — Create System DSNs
# ═════════════════════════════════════════════════════════════════════════════

Write-Step "STEP 1 — Creating System DSNs"

# Ensure ODBC Data Sources key exists
if (-not (Test-Path $DATA_SOURCES)) {
    New-Item -Path $DATA_SOURCES -Force | Out-Null
}

foreach ($dsn in $DSNs) {

    $dsnPath = "$ODBC_INI\$($dsn.Name)"

    if (Test-Path $dsnPath) {
        Write-Warn "DSN '$($dsn.Name)' already exists — skipping creation."
        Write-Info  "Delete it manually in ODBC Data Source Administrator if you want to recreate it."
        $summary.Skipped += $dsn.Name
        continue
    }

    try {
        # Create the DSN registry key
        New-Item -Path $dsnPath -Force | Out-Null

        # Core connection settings
        Set-ItemProperty -Path $dsnPath -Name "Driver"                  -Value $DRIVER_NAME
        Set-ItemProperty -Path $dsnPath -Name "Host"                    -Value $dsn.Host
        Set-ItemProperty -Path $dsnPath -Name "Port"                    -Value ([string]$dsn.Port)
        Set-ItemProperty -Path $dsnPath -Name "UID"                     -Value $Username
        Set-ItemProperty -Path $dsnPath -Name "PWD"                     -Value $Password

        # Auth
        Set-ItemProperty -Path $dsnPath -Name "AuthenticationType"      -Value $AUTH_TYPE

        # SSL settings — hardcoded as always-on per requirements
        Set-ItemProperty -Path $dsnPath -Name "SSL"                     -Value "1"
        Set-ItemProperty -Path $dsnPath -Name "AllowSelfSignedServerCert" -Value "1"
        Set-ItemProperty -Path $dsnPath -Name "AllowHostNameCNMismatch"  -Value "1"

        # Register DSN name in the ODBC Data Sources list
        Set-ItemProperty -Path $DATA_SOURCES -Name $dsn.Name -Value $DRIVER_NAME

        Write-OK "DSN '$($dsn.Name)' created → $($dsn.Host):$($dsn.Port)"
        $summary.Created += $dsn.Name
    }
    catch {
        Write-Fail "Failed to create DSN '$($dsn.Name)': $_"
        $summary.Failed += $dsn.Name
    }
}

# ═════════════════════════════════════════════════════════════════════════════
#  STEP 2 — Set Machine-level Environment Variables
# ═════════════════════════════════════════════════════════════════════════════

Write-Step "STEP 2 — Setting Machine-level Environment Variables"

$envVars = @{
    $ENV_USERNAME_KEY = $Username
    $ENV_PASSWORD_KEY = $Password
}

foreach ($key in $envVars.Keys) {
    try {
        [System.Environment]::SetEnvironmentVariable($key, $envVars[$key], "Machine")
        Write-OK "Environment variable '$key' set at Machine scope."
    }
    catch {
        Write-Fail "Failed to set environment variable '$key': $_"
        $summary.Failed += "EnvVar:$key"
    }
}

# ═════════════════════════════════════════════════════════════════════════════
#  SUMMARY
# ═════════════════════════════════════════════════════════════════════════════

Write-Host ""
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
Write-Host " StarburstSetup — Summary" -ForegroundColor Cyan
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan

if ($summary.Created.Count -gt 0) {
    Write-OK  "DSNs Created   : $($summary.Created -join ', ')"
}
if ($summary.Skipped.Count -gt 0) {
    Write-Warn "DSNs Skipped   : $($summary.Skipped -join ', ') (already existed)"
}
if ($summary.Failed.Count -gt 0) {
    Write-Fail "Failed items   : $($summary.Failed -join ', ')"
    Write-Info  "→ Re-run as Administrator or create them manually."
} else {
    Write-OK  "All steps completed successfully."
    Write-Info  "→ Restart Visual Studio / your app to pick up the new environment variables."
}

Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━`n" -ForegroundColor Cyan