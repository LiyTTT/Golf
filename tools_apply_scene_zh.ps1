$ErrorActionPreference = "Stop"
$root = "F:\pojie\Program\GolfOrbit\ExportedProject"
$mapPath = Join-Path $root "scene_zh_replacements.tsv"
$scenes = @(
  (Join-Path $root "Assets\GameAssets\Scenes\MainScene.unity"),
  (Join-Path $root "Assets\GameAssets\Scenes\MainSceneOldUI.unity")
)

$pairs = New-Object System.Collections.Generic.List[object]
Get-Content $mapPath -Encoding UTF8 | ForEach-Object {
  $line = $_
  if (-not $line) { return }
  $idx = $line.IndexOf("`t")
  if ($idx -lt 0) { return }
  $en = $line.Substring(0, $idx)
  $zh = $line.Substring($idx + 1)
  $pairs.Add([pscustomobject]@{ En = $en; Zh = $zh; Len = $en.Length })
}

# longest first to avoid partial overlaps
$pairs = $pairs | Sort-Object Len -Descending

foreach ($scene in $scenes) {
  if (-not (Test-Path $scene)) { Write-Output ("skip missing " + $scene); continue }
  $text = [System.IO.File]::ReadAllText($scene, [System.Text.Encoding]::UTF8)
  $count = 0
  foreach ($p in $pairs) {
    $before = $text
    $text = $text.Replace($p.En, $p.Zh)
    if ($text -ne $before) {
      $n = ([regex]::Matches($before, [regex]::Escape($p.En))).Count
      $count += $n
    }
  }

  # VIP terms long string if still English
  $vipEn = "m_Text: 'VIP subscription offers a weekly subscription"
  if ($text.Contains($vipEn)) {
    $vipZh = "m_Text: VIP ????????? 3 ????????????? {[WEEKLY_PRICE]} ??????????5 ??????????????? x3?????????????????????? 24 ???????????? iTunes ???????????????? 24 ????????????????????????????????????????????????????????"
    # replace whole line starting with that prefix
    $text = [regex]::Replace($text, "(?m)^m_Text: 'VIP subscription offers a weekly subscription.*?$'", [System.Text.RegularExpressions.MatchEvaluator]{ param($m) $vipZh })
    $count++
  }

  $utf8 = New-Object System.Text.UTF8Encoding $false
  [System.IO.File]::WriteAllText($scene, $text, $utf8)
  Write-Output ("scene=" + [IO.Path]::GetFileName($scene) + " replacements~=" + $count)
}
