# -----------------------------------------------------------------------------
#  Setup-Starburst.ps1
#  Runs elevated. Prompts developer for credentials and server details.
#  Creates Starburst System DSNs in registry and sets Machine env vars.
#  Called automatically by install.ps1 on first Install-Package.
# -----------------------------------------------------------------------------

param(
    [string]$DefaultTestHost = "itci-starburst-01",
    [string]$DefaultTestPort = "8443",
    [string]$DefaultProdHost = "starburst-starburst.apps.itc-ocp-mdp.maman.iai",
    [string]$DefaultProdPort = "443"
)

# -- Helper functions ---------------------------------------------------------

function Read-NonEmpty {
    param([string]$Prompt, [bool]$IsPassword = $false)
    $value = ""
    while ([string]::IsNullOrWhiteSpace($value)) {
        Write-Host "  $Prompt : " -ForegroundColor Cyan -NoNewline
        if ($IsPassword) {
            $secure = Read-Host -AsSecureString
            $value  = [Runtime.InteropServices.Marshal]::PtrToStringAuto(
                        [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure))
        } else {
            $value = Read-Host
        }
        if ([string]::IsNullOrWhiteSpace($value)) {
            Write-Host "  [!] This field is required." -ForegroundColor Red
        }
    }
    return $value
}

function Read-WithDefault {
    param([string]$Prompt, [string]$Default)
    Write-Host "  $Prompt [Enter = $Default] : " -ForegroundColor Cyan -NoNewline
    $value = Read-Host
    if ($value.Trim() -eq "") { return $Default } else { return $value.Trim() }
}

function Create-DSN {
    param([string]$Name, [string]$ServerHost, [string]$Port, [string]$Username, [string]$Password)

    $DRIVER       = "Starburst ODBC Driver"
    $AUTH         = "LDAP Authentication"
    $ODBC_INI     = "HKLM:\SOFTWARE\ODBC\ODBC.INI"
    $DATA_SOURCES = "HKLM:\SOFTWARE\ODBC\ODBC.INI\ODBC Data Sources"
    $dsnPath      = "$ODBC_INI\$Name"

    # Ensure ODBC Data Sources key exists
    if (-not (Test-Path $DATA_SOURCES)) {
        New-Item -Path $DATA_SOURCES -Force | Out-Null
    }

    if (Test-Path $dsnPath) {
        Write-Host "  SKIP  DSN '$Name' already exists." -ForegroundColor Yellow
        return
    }

    try {
        New-Item -Path $dsnPath -Force | Out-Null
        Set-ItemProperty -Path $dsnPath -Name "Driver"                    -Value $DRIVER
        Set-ItemProperty -Path $dsnPath -Name "Host"                      -Value $ServerHost
        Set-ItemProperty -Path $dsnPath -Name "Port"                      -Value $Port
        Set-ItemProperty -Path $dsnPath -Name "UID"                       -Value $Username
        Set-ItemProperty -Path $dsnPath -Name "PWD"                       -Value $Password
        Set-ItemProperty -Path $dsnPath -Name "AuthenticationType"        -Value $AUTH
        Set-ItemProperty -Path $dsnPath -Name "SSL"                       -Value "1"
        Set-ItemProperty -Path $dsnPath -Name "AllowSelfSignedServerCert" -Value "1"
        Set-ItemProperty -Path $dsnPath -Name "AllowHostNameCNMismatch"   -Value "1"
        Set-ItemProperty -Path $DATA_SOURCES -Name $Name                  -Value $DRIVER
        Write-Host "  OK    DSN '$Name' created -> $($ServerHost):$($Port)" -ForegroundColor Green
    } catch {
        Write-Host "  FAIL  DSN '$Name': $_" -ForegroundColor Red
    }
}

# =============================================================================
#  MAIN
# =============================================================================

Write-Host ""
Write-Host "=================================================" -ForegroundColor Cyan
Write-Host "  StarburstHelper - Machine Setup               " -ForegroundColor Cyan
Write-Host "=================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "  Press Enter to accept the default value shown." -ForegroundColor Gray
Write-Host "  Required fields must be filled in."             -ForegroundColor Gray
Write-Host ""

# -- CREDENTIALS --------------------------------------------------------------

Write-Host "--- CREDENTIALS (required) ---" -ForegroundColor Magenta
Write-Host ""

$username = Read-NonEmpty -Prompt "Starburst Username"
$password = Read-NonEmpty -Prompt "Starburst Password" -IsPassword $true

# -- PRODUCTION SERVER --------------------------------------------------------

Write-Host ""
Write-Host "--- PRODUCTION SERVER ---" -ForegroundColor Magenta
Write-Host ""

$prodHost = Read-WithDefault -Prompt "Production Host" -Default $DefaultProdHost
$prodPort = Read-WithDefault -Prompt "Production Port" -Default $DefaultProdPort

# -- TEST / DEV SERVER --------------------------------------------------------

Write-Host ""
Write-Host "--- TEST / DEV SERVER ---" -ForegroundColor Magenta
Write-Host ""

$testHost = Read-WithDefault -Prompt "Test/Dev Host" -Default $DefaultTestHost
$testPort = Read-WithDefault -Prompt "Test/Dev Port" -Default $DefaultTestPort

# -- CREATE DSNs --------------------------------------------------------------

Write-Host ""
Write-Host "--- CREATING ODBC DSNs ---" -ForegroundColor Magenta
Write-Host ""

Create-DSN -Name "Starburst_dev"  -ServerHost $testHost -Port $testPort -Username $username -Password $password
Create-DSN -Name "Starburst_prod" -ServerHost $prodHost -Port $prodPort -Username $username -Password $password

# -- SET ENVIRONMENT VARIABLES ------------------------------------------------

Write-Host ""
Write-Host "--- SETTING ENVIRONMENT VARIABLES ---" -ForegroundColor Magenta
Write-Host ""

try {
    [System.Environment]::SetEnvironmentVariable("STARBURST_USERNAME", $username, "Machine")
    Write-Host "  OK    STARBURST_USERNAME set at Machine scope." -ForegroundColor Green
} catch {
    Write-Host "  FAIL  STARBURST_USERNAME: $_" -ForegroundColor Red
}

try {
    [System.Environment]::SetEnvironmentVariable("STARBURST_PASSWORD", $password, "Machine")
    Write-Host "  OK    STARBURST_PASSWORD set at Machine scope." -ForegroundColor Green
} catch {
    Write-Host "  FAIL  STARBURST_PASSWORD: $_" -ForegroundColor Red
}

# -- SUMMARY ------------------------------------------------------------------

Write-Host ""
Write-Host "=================================================" -ForegroundColor Green
Write-Host "  Setup complete!                               " -ForegroundColor Green
Write-Host "=================================================" -ForegroundColor Green
Write-Host ""
Write-Host "  Username    : $username"               -ForegroundColor Gray
Write-Host "  Password    : ********"                -ForegroundColor Gray
Write-Host "  Prod Server : $prodHost : $prodPort"   -ForegroundColor Gray
Write-Host "  Test Server : $testHost : $testPort"   -ForegroundColor Gray
Write-Host ""
Write-Host "  NEXT STEPS:" -ForegroundColor Yellow
Write-Host "  1. Restart Visual Studio to load new environment variables." -ForegroundColor White
Write-Host "  2. If using IIS, run: iisreset"                              -ForegroundColor White
Write-Host ""

Read-Host "Press Enter to close this window"