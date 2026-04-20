# -----------------------------------------------------------------------------
#  Setup-Starburst.ps1
#  Runs elevated. Creates Starburst System DSNs and sets Machine env vars.
#  Called automatically by install.ps1 on first Install-Package.
# -----------------------------------------------------------------------------

param(
    [string]$TestHost,
    [string]$TestPort,
    [string]$ProdHost,
    [string]$ProdPort,
    [string]$Username,
    [string]$Password
)

Write-Host ''
Write-Host '=================================================' -ForegroundColor Cyan
Write-Host '  StarburstHelper - Machine Setup               ' -ForegroundColor Cyan
Write-Host '=================================================' -ForegroundColor Cyan
Write-Host ''

# -- Constants ----------------------------------------------------------------

$DRIVER       = "Starburst ODBC Driver"
$AUTH         = "LDAP Authentication"
$ODBC_INI     = "HKLM:\SOFTWARE\ODBC\ODBC.INI"
$DATA_SOURCES = "HKLM:\SOFTWARE\ODBC\ODBC.INI\ODBC Data Sources"

# -- Ensure ODBC Data Sources key exists --------------------------------------

if (-not (Test-Path $DATA_SOURCES)) {
    New-Item -Path $DATA_SOURCES -Force | Out-Null
}

# -- DSN definitions ----------------------------------------------------------

$DSNs = @(
    @{ Name = "Starburst_avi_test"; Host = $TestHost; Port = $TestPort },
    @{ Name = "Starburst_avi_prod"; Host = $ProdHost; Port = $ProdPort }
)

# -- Create DSNs --------------------------------------------------------------

foreach ($dsn in $DSNs) {
    $dp = "$ODBC_INI\$($dsn.Name)"
    if (Test-Path $dp) {
        Write-Host "  SKIP  DSN '$($dsn.Name)' already exists." -ForegroundColor Yellow
    } else {
        try {
            New-Item -Path $dp -Force | Out-Null
            Set-ItemProperty -Path $dp -Name "Driver"                    -Value $DRIVER
            Set-ItemProperty -Path $dp -Name "Host"                      -Value $dsn.Host
            Set-ItemProperty -Path $dp -Name "Port"                      -Value $dsn.Port
            Set-ItemProperty -Path $dp -Name "UID"                       -Value $Username
            Set-ItemProperty -Path $dp -Name "PWD"                       -Value $Password
            Set-ItemProperty -Path $dp -Name "AuthenticationType"        -Value $AUTH
            Set-ItemProperty -Path $dp -Name "SSL"                       -Value "1"
            Set-ItemProperty -Path $dp -Name "AllowSelfSignedServerCert" -Value "1"
            Set-ItemProperty -Path $dp -Name "AllowHostNameCNMismatch"   -Value "1"
            Set-ItemProperty -Path $DATA_SOURCES -Name $dsn.Name         -Value $DRIVER
            Write-Host "  OK    DSN '$($dsn.Name)' created -> $($dsn.Host):$($dsn.Port)" -ForegroundColor Green
        } catch {
            Write-Host "  FAIL  DSN '$($dsn.Name)': $_" -ForegroundColor Red
        }
    }
}

# -- Set Machine environment variables ----------------------------------------

Write-Host ''
try {
    [System.Environment]::SetEnvironmentVariable("STARBURST_USERNAME", $Username, "Machine")
    Write-Host "  OK    STARBURST_USERNAME set at Machine scope." -ForegroundColor Green
} catch {
    Write-Host "  FAIL  STARBURST_USERNAME: $_" -ForegroundColor Red
}

try {
    [System.Environment]::SetEnvironmentVariable("STARBURST_PASSWORD", $Password, "Machine")
    Write-Host "  OK    STARBURST_PASSWORD set at Machine scope." -ForegroundColor Green
} catch {
    Write-Host "  FAIL  STARBURST_PASSWORD: $_" -ForegroundColor Red
}

Write-Host ''
Write-Host '=================================================' -ForegroundColor Green
Write-Host '  Setup complete.                               ' -ForegroundColor Green
Write-Host '  Restart Visual Studio to load env vars.       ' -ForegroundColor Green
Write-Host '=================================================' -ForegroundColor Green
Write-Host ''
Read-Host 'Press Enter to close this window'
