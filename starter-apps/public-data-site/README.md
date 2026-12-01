[Workshop home](../../README.md) / [Exercise 1](../../labs/exercises/01-public-data-website.md) / **Website starter**

# Public-data website starter

Follow [Exercise 1](../../labs/exercises/01-public-data-website.md).
The HTML is intentionally minimal: participants use Copilot to build the explorer.
No advance preparation or personal data is needed. Use your work laptop or lab
and complete the [day-of dependencies check](../../labs/00-setup.md).

- `Get-PublicSnapshot.ps1`: reviewed PowerShell 7 helper fetching the USGS M2.5+
  past-day GeoJSON feed. It saves a small normalized public snapshot, not an API key.
- `data\earthquakes.json`: generated public snapshot; organizers refresh/review
  before delivery, and participants can refresh during the exercise.
  The timestamp and count are the actual retrieval result, not fixed lab expectations.
- `data\earthquakes.synthetic.json`: four fictional records for repeatable edge-case checks.
  Never label these records as USGS observations.
- `index.html`: starting point for the participant's generated page.

From repo root:

```powershell
pwsh -File .\starter-apps\public-data-site\Get-PublicSnapshot.ps1
python -m http.server 5500 --bind 127.0.0.1 --directory .\starter-apps\public-data-site
```

Open `http://127.0.0.1:5500`; stop the server with Ctrl+C. Python 3 is only used
as a local static server; an organizer-approved equivalent is fine. Do not serve
the whole repository or bind to a shared network address.

Credit: U.S. Geological Survey. USGS-produced data are generally U.S. public
domain; see [USGS copyrights and credits](https://www.usgs.gov/information-policies-and-instructions/copyrights-and-credits).
This does not license logos, all linked content, or third-party media. We fetch
data from the documented API, not scrape arbitrary websites or reuse branding.
No endorsement is implied. This training site is not an emergency service.

The helper intentionally fails on an unexpected feed or network failure instead
of claiming that an old snapshot is fresh. Zero events is a valid result.
An offline run can use the prepared public snapshot with its original timestamp;
a synthetic-only run is a learning fallback, not completion of the public-data objective.
