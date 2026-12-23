param(
	[ValidateSet("all","net","net-x86","net-x64","linux-x64")]
	[string]$buildtfm = 'all',
	# Has no effect: the script always uses dotnet. Accepted so existing command lines keep working.
	[switch]$NoMsbuild
	)
$ErrorActionPreference = 'Stop'

$net_tfm = 'net10.0'
$configuration = 'Release'
$net_baseoutput = "dnSpy/dnSpy/bin/$configuration"
$apphostpatcher_dir = "Build/AppHostPatcher"
# Windows PowerShell doesn't have $IsWindows
$windows = $env:OS -eq 'Windows_NT'

function Build-Net {
    Write-Host 'Building .NET x86 and x64 binaries'

    $outdir = "$net_baseoutput/$net_tfm"

    dotnet build -v:m -c $configuration -f $net_tfm
    if ($LASTEXITCODE) { exit $LASTEXITCODE }

    Write-Host "Patching .NET apphosts"

    # move all files to a bin sub dir but keep the exe apphosts
    Rename-Item $outdir bin
    New-Item -ItemType Directory $outdir > $null
    Move-Item $net_baseoutput/bin $outdir
    $ext = if ($windows) { '.exe' } else { '' }
    foreach ($exe in "dnSpy$ext", "dnSpy-x86$ext", "dnSpy.Console$ext") {
        Move-Item $outdir/bin/$exe $outdir
        dotnet $apphostpatcher_dir/bin/$configuration/$net_tfm/AppHostPatcher.dll $outdir/$exe -d bin
        if ($LASTEXITCODE) { exit $LASTEXITCODE }
    }
}

function Build-SelfContainedNet {
	param([string]$rid, [string]$ext)

	Write-Host "Building self contained .NET $rid binaries"

	$outdir = "$net_baseoutput/$net_tfm/$rid"
	$publishDir = "$outdir/publish"

	dotnet publish -v:m -c $configuration -f $net_tfm -r $rid --self-contained
	if ($LASTEXITCODE) { exit $LASTEXITCODE }

    Write-Host "Patching self contained .NET $rid apphosts"

	# move all files to a bin sub dir but keep the exe apphosts
	$tmpbin = 'tmpbin'
	Rename-Item $publishDir $tmpbin
	New-Item -ItemType Directory $publishDir > $null
	Move-Item $outdir/$tmpbin $publishDir
	Rename-Item $publishDir/$tmpbin bin
	foreach ($exe in "dnSpy$ext", "dnSpy.Console$ext") {
		Move-Item $publishDir/bin/$exe $publishDir
		dotnet $apphostpatcher_dir/bin/$configuration/$net_tfm/AppHostPatcher.dll $publishDir/$exe -d bin
		if ($LASTEXITCODE) { exit $LASTEXITCODE }
	}
}

$buildNet           = $buildtfm -eq 'all' -or $buildtfm -eq 'net'
$buildNetX86        = $buildtfm -eq 'all' -or $buildtfm -eq 'net-x86'
$buildNetX64        = $buildtfm -eq 'all' -or $buildtfm -eq 'net-x64'
# Files created on Windows have no executable bit, so 'all' leaves the Linux build out there
$buildLinuxX64      = ($buildtfm -eq 'all' -and !$windows) -or $buildtfm -eq 'linux-x64'

Write-Host 'Building AppHostPatcher tool'
dotnet build -v:m -c $configuration -f $net_tfm $apphostpatcher_dir/AppHostPatcher.csproj
if ($LASTEXITCODE) { exit $LASTEXITCODE }

if ($buildNet) {
    Build-Net
}

if ($buildNetX86) {
	Build-SelfContainedNet win-x86 .exe
}

if ($buildNetX64) {
	Build-SelfContainedNet win-x64 .exe
}

if ($buildLinuxX64) {
	Build-SelfContainedNet linux-x64
}
