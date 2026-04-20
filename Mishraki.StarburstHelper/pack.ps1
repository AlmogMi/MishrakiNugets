param(
    [switch]$minor,
    [switch]$major
)

$nuspec = "Mishraki.StarburstHelper.nuspec"
[xml]$xml = Get-Content $nuspec

$version = $xml.package.metadata.version
$parts = $version.Split('.')
$maj = [int]$parts[0]
$min = [int]$parts[1]
$patch = [int]$parts[2]

if ($major) {
    $maj++
    $min = 0
    $patch = 0
} elseif ($minor) {
    $min++
    $patch = 0
} else {
    $patch++
}

$newVersion = "$maj.$min.$patch"
$xml.package.metadata.version = $newVersion
$xml.Save((Resolve-Path $nuspec))

Write-Host "Version bumped: $version -> $newVersion"

msbuild Mishraki.StarburstHelper.csproj /p:Configuration=Release
nuget pack $nuspec -Properties Configuration=Release