Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$projectRoot = Split-Path -Parent $PSScriptRoot
$outputPath = Join-Path $projectRoot "publish"
$exePath = Join-Path $outputPath "DancingRat.exe"
$gifPath = Join-Path $projectRoot "rat-dance.gif"

$compiler = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $compiler)) {
    $compiler = Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319\csc.exe"
}

New-Item -ItemType Directory -Force -Path $outputPath | Out-Null

$compilerArgs = @(
    "/nologo",
    "/target:winexe",
    "/platform:x64",
    "/optimize+",
    "/out:$exePath",
    "/resource:$gifPath,DancingRat.rat-dance.gif",
    "/reference:System.dll",
    "/reference:System.Core.dll",
    "/reference:System.Drawing.dll",
    "/reference:System.Windows.Forms.dll",
    (Join-Path $projectRoot "Program.cs"),
    (Join-Path $projectRoot "RatOverlayForm.cs"),
    (Join-Path $projectRoot "GlobalKeyboardHook.cs")
)

& $compiler @compilerArgs
if ($LASTEXITCODE -ne 0) {
    throw "C# compiler failed with exit code $LASTEXITCODE"
}

Write-Host "Published to $outputPath"
