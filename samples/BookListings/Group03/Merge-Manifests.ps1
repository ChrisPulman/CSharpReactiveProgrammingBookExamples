$ErrorActionPreference = 'Stop'
$replacementRows = @()
$validationRows = @()
foreach ($slice in @('Industrial', 'UI', 'Streams')) {
    $replacementRows += @(Get-Content -LiteralPath (Join-Path $PSScriptRoot "$slice/replacements.json") -Raw | ConvertFrom-Json)
    $validationRows += @(Get-Content -LiteralPath (Join-Path $PSScriptRoot "$slice/validation.json") -Raw | ConvertFrom-Json)
}
foreach ($rows in @(@{ Name = 'replacements'; Rows = $replacementRows }, @{ Name = 'validation'; Rows = $validationRows })) {
    $ids = @($rows.Rows | Sort-Object id | ForEach-Object { [int]$_.id })
    if (($ids -join ',') -ne ((53..78) -join ',')) {
        throw "$($rows.Name) must contain every listing from 53 to 78 exactly once."
    }
}
foreach ($row in $replacementRows) {
    if (-not (Test-Path -LiteralPath $row.sourceFile -PathType Leaf)) { throw "Missing source for listing $($row.id): $($row.sourceFile)" }
    if (-not (Test-Path -LiteralPath $row.project -PathType Leaf)) { throw "Missing project for listing $($row.id): $($row.project)" }
    if ([string]::IsNullOrWhiteSpace($row.code)) { throw "Empty replacement for listing $($row.id)." }
}
$replacementRows | Sort-Object id | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'group03-replacements.json') -Encoding utf8
$validationRows | Sort-Object id | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'group03-validation.json') -Encoding utf8
Write-Output 'Merged 26 replacements and 26 validation records.'
