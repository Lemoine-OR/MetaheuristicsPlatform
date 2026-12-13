[CmdletBinding()] # Enable standard PowerShell advanced-script binding.
param( # Allow callers to select the inputs used by the documentation script.
    [string]$Root = (Split-Path -Parent $PSScriptRoot) # Default to the repository containing this script.
) # Finish declaring the input parameters before running the script.

$ErrorActionPreference = "Stop" # Stop the script when a command reports an error instead of proceeding with incomplete output.
Set-StrictMode -Version Latest # Surface missing variables and other invalid operations during script execution.

function Get-DocumentationTextWithoutCodeFences(
    [string]$Path) {

    $text =
        [System.IO.File]::ReadAllText( # Read the full input into memory before processing its contents.
            $Path,
            [System.Text.Encoding]::UTF8) # Use UTF-8 so non-ASCII names and scientific notation are read consistently.

    return [regex]::Replace(
        $text,
        '(?ms)```.*?```',
        '')
}

function Get-InvalidDoxygenMathEscapes(
    [string]$Text) {

    $patterns =
        @(
            # Doxygen inline/display math delimiters must be \f$, \f[, \f].
            '\\\\f(?:\$|\[|\])',

            # TeX commands inside those formulas use one command backslash.
            # Two backslashes are reserved for TeX line breaks and are valid
            # only when they are not immediately starting another command.
            '\\\\(?:begin|end|min|max|argmin|argmax|mathcal|mathbb|operatorname|text|prod|sum|quad|qquad|sim|in|subseteq|supseteq|prec|ge|le|ldots|cdot|frac|sqrt)\b'
        )

    $found =
        New-Object System.Collections.Generic.List[string]

    foreach ($pattern in $patterns) {
        foreach ($match in [regex]::Matches(
            $Text,
            $pattern)) {

            $found.Add(
                [string]$match.Value)
        }
    }

    return @($found)
}

# Regression self-tests:
# single command backslashes + a genuine TeX line break are valid.
$validFixture =
    '\f[\begin{aligned}x&=1,\\y&=2\end{aligned}\f]'

if (@(Get-InvalidDoxygenMathEscapes $validFixture).Count -ne 0) { # Check the number of matching entries before using the result.
    throw "Doxygen markup safety self-test: valid Doxygen/TeX mathematics was rejected." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$invalidFixture =
    '\\f[\\begin{aligned}x=1\\end{aligned}\\f]'

if (@(Get-InvalidDoxygenMathEscapes $invalidFixture).Count -lt 2) { # Check the number of matching entries before using the result.
    throw "Doxygen markup safety self-test: doubled Doxygen/TeX escaping was not detected." # Fail when the result count does not meet the contract.
} # Continue only with the expected number of matches.

$files =
    @(
        Join-Path $Root "docs\mainpage.md"
    ) +
    @(
        Get-ChildItem `
            -LiteralPath (Join-Path $Root "docs\pages") `
            -Recurse `
            -File `
            -Filter "*.md" |
        ForEach-Object {
            $_.FullName
        }
    )

foreach ($path in $files) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { # Require the resolved input to exist as a file.
        continue
    }

    $text =
        Get-DocumentationTextWithoutCodeFences `
            -Path $path

    $invalid =
        @(Get-InvalidDoxygenMathEscapes $text)

    if ($invalid.Count -ne 0) {
        $relative =
            $path.Substring($Root.Length).TrimStart('\')

        throw (
            (
                "Doxygen markup safety: '{0}' contains doubled Doxygen/TeX command escaping: {1}. " +
                "PowerShell here-strings preserve backslashes literally; use one backslash for commands " +
                "and two only for TeX line breaks."
            ) -f
            $relative,
            (($invalid | Sort-Object -Unique) -join ", "))
    }
}

Write-Host `
    "Doxygen markup safety passed: command backslashes are canonical and TeX line breaks remain valid." `
    -ForegroundColor Green # Make the success message easy to distinguish in console output.