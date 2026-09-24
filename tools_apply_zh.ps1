$ErrorActionPreference = "Stop"
$root = "F:\pojie\Program\GolfOrbit\ExportedProject"
$prefab = Join-Path $root "Assets\Resources\I2Languages.prefab"
$mapPath = Join-Path $root "i2_terms_zh.tsv"

$map = @{}
Get-Content $mapPath -Encoding UTF8 | ForEach-Object {
  $line = $_.TrimEnd()
  if (-not $line) { return }
  $idx = $line.IndexOf("`t")
  if ($idx -lt 0) { return }
  $term = $line.Substring(0, $idx)
  $zh = $line.Substring($idx + 1)
  $map[$term] = $zh
}

function Format-YamlString([string]$s) {
  if ($null -eq $s) { return '""' }
  if ($s -match '[:#\[\]\{\}"''\n\\>]' -or $s -match '^\s' -or $s -match '\s$' -or $s -eq '' -or $s -match '[,&*!|?%@`]') {
    $escaped = $s.Replace('\', '\\').Replace('"', '\"').Replace("`r", "").Replace("`n", '\n')
    return '"' + $escaped + '"'
  }
  return $s
}

$lines = [System.Collections.Generic.List[string]]::new()
$lines.AddRange([string[]](Get-Content $prefab -Encoding UTF8))

$out = New-Object System.Collections.Generic.List[string]
$i = 0
$currentTerm = $null
$langCount = 0
$translatedTerms = 0
$missingTerms = New-Object System.Collections.Generic.List[string]
$slotWrites = 0

while ($i -lt $lines.Count) {
  $line = $lines[$i]

  if ($line -eq "  - Name: English") {
    $out.Add("  - Name: Chinese")
    $i++
    continue
  }
  if ($line -eq "    Code: en") {
    $out.Add("    Code: zh-CN")
    $i++
    continue
  }
  if ($line -eq "  IgnoreDeviceLanguage: 0") {
    $out.Add("  IgnoreDeviceLanguage: 1")
    $i++
    continue
  }

  if ($line -match '^\s+- Term:\s*(.+)\s*$') {
    $currentTerm = $Matches[1]
    $langCount = 0
    $out.Add($line)
    $i++
    continue
  }

  if ($line -match '^\s+Languages:\s*$') {
    $out.Add($line)
    $i++
    $zh = $null
    if ($currentTerm -and $map.ContainsKey($currentTerm)) {
      $zh = $map[$currentTerm]
      $translatedTerms++
    } else {
      if ($currentTerm) { $missingTerms.Add($currentTerm) }
    }

    while ($i -lt $lines.Count -and $lines[$i] -match '^\s+- ') {
      if ($null -ne $zh) {
        $out.Add("    - " + (Format-YamlString $zh))
        $slotWrites++
      } else {
        $out.Add($lines[$i])
      }
      $i++
      $langCount++
    }
    continue
  }

  $out.Add($line)
  $i++
}

$utf8 = New-Object System.Text.UTF8Encoding $false
[System.IO.File]::WriteAllLines($prefab, $out.ToArray(), $utf8)
Write-Output ("translated_terms={0} slot_writes={1} missing={2}" -f $translatedTerms, $slotWrites, $missingTerms.Count)
if ($missingTerms.Count -gt 0) {
  Write-Output ("MISSING: " + ($missingTerms -join ", "))
}

# verify sample
$sample = Select-String -Path $prefab -Pattern "ad_loading|Name: Chinese|Code: zh-CN|????" -Encoding UTF8 | Select-Object -First 10
$sample | ForEach-Object { $_.Line }
