# C# Rewrite Handoff: ITJobCafe Job Scraper

## Summary

The current `job_scraper` is not a third-party product or downloadable vendor package. It is a custom in-house Python scraper in this repo:

`job_scraper/`

It currently pulls job data from a mix of:

1. Public ATS APIs
2. Rendered career pages
3. Optional scraping proxy services

## Current Source Types

### 1. Greenhouse

Uses Greenhouse public jobs API directly.

Endpoint pattern:
`https://boards-api.greenhouse.io/v1/boards/{slug}/jobs?content=true`

Notes:
- No scraping proxy required for basic use
- Returns structured JSON
- Easiest parser to port to C#

Current parser:
`job_scraper/scraper/ats_parsers/greenhouse.py`

## 2. Lever

Uses Lever public postings API directly.

Endpoint pattern:
`https://api.lever.co/v0/postings/{slug}?mode=json`

Notes:
- No scraping proxy required for basic use
- Returns structured JSON
- Also straightforward to port to C#

Current parser:
`job_scraper/scraper/ats_parsers/lever.py`

## 3. Workday

Current implementation scrapes employer Workday career pages as HTML.

Notes:
- Current repo does not use a stable public JSON endpoint for Workday
- Fetches rendered page HTML
- Parses job cards from markup
- More brittle than Greenhouse / Lever

Current parser:
`job_scraper/scraper/ats_parsers/workday.py`

## 4. Generic Career Pages

Fallback parser for non-standard career pages.

Current parser:
`job_scraper/scraper/ats_parsers/generic.py`

## Scraping Provider Layer

The repo has an optional provider abstraction for fetching pages.

Configured in:
`job_scraper/config.py`

HTTP client implementation:
`job_scraper/scraper/scraper_client.py`

Supported providers:
- `scrapingbee` (default)
- `brightdata` (alternate)
- direct fetch mode for public endpoints

### Important distinction

These are page-fetching providers, not job-data providers.

Job-data sources are:
- Greenhouse
- Lever
- Workday pages
- Generic employer career pages

Fetch providers are:
- ScrapingBee
- Bright Data
- direct HTTP

## No External Download Link

There is no separate downloadable scraper package from a vendor.

The implementation is already in the repo:

- `job_scraper/main.py`
- `job_scraper/config.py`
- `job_scraper/scraper/scraper_client.py`
- `job_scraper/scraper/ats_parsers/`

There is also a simple demo:
`job_scraper/demo.py`

## Recommended C# Rewrite Order

### Phase 1

Port:
- Greenhouse
- Lever

Reason:
- Clean public JSON
- Lowest complexity
- Fastest path to working output

### Phase 2

Port:
- Workday

Reason:
- Requires HTML parsing
- More brittle
- Likely needs retry / rendering strategy

### Phase 3

Port:
- Generic parser
- proxy provider abstraction
- SQL import
- XML export polishing

## Suggested C# Architecture

### Interfaces

```csharp
public interface IScraperClient
{
    Task<string?> FetchPageAsync(string url, bool renderJs = false);
    Task<string?> FetchJsonAsync(string url);
}
```

```csharp
public interface IAtsParser
{
    Task<List<ScrapedJob>> ParseAsync(Company company);
}
```

### Parser classes

- `GreenhouseParser`
- `LeverParser`
- `WorkdayParser`
- `GenericParser`

### Core models

- `Company`
- `ScrapedJob`

## Minimum Fields To Preserve

The C# version should preserve these fields:

- `Title`
- `Company`
- `BriefInfo`
- `City`
- `State`
- `ZipCode`
- `Url`
- `JobReference`
- `PostedAt`
- `Description`

## Job Reference Logic

The current Python code generates deterministic job references using hashes. Keep that behavior in C# so downstream dedup does not break.

Examples:
- Greenhouse: hash of `gh-{slug}-{jobId}`
- Lever: hash of `lever-{slug}-{jobId}`
- Workday: hash of `wd-{slug}-{title}-{location}`

## Output Pipeline

Current pipeline in Python:

1. Load companies
2. Scrape jobs
3. Save JSON
4. Generate Indeed-compatible XML
5. Optionally import to SQL Server

CLI entry point:
`job_scraper/main.py`

## Best Immediate Task

Best first C# milestone:

1. Port Greenhouse parser
2. Port Lever parser
3. Match current output shape
4. Generate the same `ScrapedJob` structure
5. Defer Workday until APIs are stable

## Repo References

Main files:
- `job_scraper/main.py`
- `job_scraper/config.py`
- `job_scraper/demo.py`
- `job_scraper/scraper/scraper_client.py`
- `job_scraper/scraper/ats_parsers/greenhouse.py`
- `job_scraper/scraper/ats_parsers/lever.py`
- `job_scraper/scraper/ats_parsers/workday.py`
- `job_scraper/scraper/ats_parsers/generic.py`
