# ─────────────────────────────────────────────────────────────────────────────
#  install.ps1  (NuGet install script — runs automatically on Install-Package)
#  Injects required appSettings keys into the project's web.config / app.config
# ─────────────────────────────────────────────────────────────────────────────

param($installPath, $toolsPath, $package, $project)

function Write-NuGet-OK   { param($msg) Write-Host "[StarburstHelper] ✅ $msg" -ForegroundColor Green }
function Write-NuGet-Warn { param($msg) Write-Host "[StarburstHelper] ⚠️  $msg" -ForegroundColor Yellow }
function Write-NuGet-Info { param($msg) Write-Host "[StarburstHelper]    $msg" -ForegroundColor Gray }

# ── Keys to inject (name → default value) ────────────────────────────────────

$keysToInject = [ordered]@{
    "StarburstEnvironment" = "Test"
    "StarburstUseDSN"      = "true"
    "StarburstCatalog"     = "hive"
    "StarburstSchema"      = "default"
}

# ── Locate app.config / web.config in the project ────────────────────────────

function Find-ConfigFile {
    param($projectItems)

    foreach ($item in $projectItems) {
        if ($item.Name -ieq "web.config" -or $item.Name -ieq "app.config") {
            return $item.Properties.Item("FullPath").Value
        }
        # Recurse into sub-folders
        if ($item.ProjectItems -and $item.ProjectItems.Count -gt 0) {
            $found = Find-ConfigFile -projectItems $item.ProjectItems
            if ($found) { return $found }
        }
    }
    return $null
}

$configPath = Find-ConfigFile -projectItems $project.ProjectItems

# ── No config found — warn and print the manual XML block ────────────────────

if (-not $configPath) {
    Write-NuGet-Warn "No app.config or web.config found in project '$($project.Name)'."
    Write-NuGet-Info  "Add the following block to your config file manually:"
    Write-Host @"

  <appSettings>
    <add key="StarburstEnvironment" value="Test" />
    <add key="StarburstUseDSN"      value="true" />
    <add key="StarburstCatalog"     value="hive" />
    <add key="StarburstSchema"      value="default" />
  </appSettings>

"@ -ForegroundColor Yellow
    return
}

Write-NuGet-Info "Config file found: $configPath"

# ── Load XML ──────────────────────────────────────────────────────────────────

[xml]$xml = Get-Content -Path $configPath -Encoding UTF8

# ── Ensure <configuration> root exists ───────────────────────────────────────

if (-not $xml.configuration) {
    Write-NuGet-Warn "Config file does not have a <configuration> root — skipping injection."
    return
}

# ── Ensure <appSettings> section exists ──────────────────────────────────────

$appSettings = $xml.configuration.appSettings

if (-not $appSettings) {
    Write-NuGet-Info "<appSettings> section not found — creating it."
    $appSettings = $xml.CreateElement("appSettings")
    $xml.configuration.AppendChild($appSettings) | Out-Null
}

# ── Inject keys (skip if already present) ────────────────────────────────────

$addedCount  = 0
$skippedCount = 0

foreach ($key in $keysToInject.Keys) {

    $existing = $appSettings.SelectSingleNode("add[@key='$key']")

    if ($existing) {
        Write-NuGet-Info "Key '$key' already exists (value: '$($existing.value)') — skipped."
        $skippedCount++
    }
    else {
        $el = $xml.CreateElement("add")
        $el.SetAttribute("key",   $key)
        $el.SetAttribute("value", $keysToInject[$key])
        $appSettings.AppendChild($el) | Out-Null
        Write-NuGet-OK "Added key '$key' = '$($keysToInject[$key])'"
        $addedCount++
    }
}

# ── Save ──────────────────────────────────────────────────────────────────────

$xml.Save($configPath)

# ── Final message ─────────────────────────────────────────────────────────────

Write-Host ""
if ($addedCount -gt 0) {
    Write-NuGet-OK "$addedCount key(s) injected into $configPath"
}
if ($skippedCount -gt 0) {
    Write-NuGet-Info "$skippedCount key(s) already existed and were skipped."
}
Write-NuGet-Info "Run StarburstSetup.ps1 (as Administrator) on each machine to create DSNs and set env vars."
Write-Host ""