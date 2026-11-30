[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$source = 'https://earthquake.usgs.gov/earthquakes/feed/v1.0/summary/2.5_day.geojson'
$feed = Invoke-RestMethod -Uri $source -TimeoutSec 30
if ($feed.type -ne 'FeatureCollection' -or $null -eq $feed.features) {
    throw 'USGS returned an unexpected feed shape. The existing snapshot was not replaced.'
}

$rows = @(
    foreach ($feature in $feed.features) {
        $properties = $feature.properties
        if ([string]::IsNullOrWhiteSpace($feature.id) -or
            [string]::IsNullOrWhiteSpace($properties.place) -or
            $null -eq $properties.time) {
            throw 'A USGS record is missing required fields. Review the feed before publishing.'
        }

        $magnitude = $null
        if ($null -ne $properties.mag) {
            $magnitude = [double]$properties.mag
            if (-not [double]::IsFinite($magnitude)) {
                throw 'A USGS record contains an invalid magnitude.'
            }
        }

        $url = [Uri]$properties.url
        if (-not $url.IsAbsoluteUri -or $url.Scheme -ne 'https' -or $url.Host -ne 'earthquake.usgs.gov') {
            throw 'A USGS record contains an unexpected event URL.'
        }

        [ordered]@{
            id = [string]$feature.id
            place = [string]$properties.place
            magnitude = $magnitude
            occurredAt = [DateTimeOffset]::FromUnixTimeMilliseconds([long]$properties.time).ToString('o')
            url = $url.AbsoluteUri
        }
    }
)

$snapshot = [ordered]@{
    dataKind = 'public-snapshot'
    sourceName = 'U.S. Geological Survey'
    sourceUrl = $source
    retrievedAt = [DateTimeOffset]::UtcNow.ToString('o')
    description = 'M2.5+ earthquakes in the past day at retrieval time. Snapshot, not live monitoring.'
    recordCount = $rows.Count
    events = $rows
}
$destination = Join-Path $PSScriptRoot 'data\earthquakes.json'
$temporary = $destination + '.tmp'
try {
    $snapshot | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $temporary -Encoding utf8
    Move-Item -LiteralPath $temporary -Destination $destination -Force
}
finally {
    if (Test-Path -LiteralPath $temporary) {
        Remove-Item -LiteralPath $temporary
    }
}
Write-Output "Saved $($rows.Count) public records to $destination. Review attribution and snapshot age before publishing."
