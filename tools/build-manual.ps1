# Builds docs/manual/SharpDispatch-Manual.pdf from the Markdown sources.
# Usage:  ./tools/build-manual.ps1
#         ./tools/build-manual.ps1 --html-only
#         ./tools/build-manual.ps1 --keep-html
param(
    [Parameter(ValueFromRemainingArguments = $true)]
    [string[]]$Arguments
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root

try {
    python tools/build_manual.py @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "Manual build failed with exit code $LASTEXITCODE."
    }
}
finally {
    Pop-Location
}
