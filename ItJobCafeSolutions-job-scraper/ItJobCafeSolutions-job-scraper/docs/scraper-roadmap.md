# Scraper Roadmap

## Current state

Current supported ATS types in repo:

- Greenhouse
- Lever
- Workday
- Generic fallback

Relevant files:

- `job_scraper/main.py`
- `job_scraper/scraper/ats_parsers/greenhouse.py`
- `job_scraper/scraper/ats_parsers/lever.py`
- `job_scraper/scraper/ats_parsers/workday.py`
- `job_scraper/scraper/ats_parsers/generic.py`

Current reality:

- the demo only covers 4 companies in `job_scraper/demo.py`
- demo output is about 829 jobs in `job_scraper/output/demo_jobs.json`
- `job_scraper/agencies.yaml` is empty in the checked-in branch

This is still stage-1 infrastructure.

## ATS coverage priorities

These tiers are directional, not an exact market-share table. They are based on current vendor prominence in recruiting software and on likely payoff for ITJobCafe's target market.

### Tier 1: build next

These matter most because they are common enough and structurally valuable:

1. iCIMS
2. SmartRecruiters
3. Jobvite
4. Ashby

Why:

- strong coverage across tech and mid-market employers
- cleaner payoff than chasing only custom sites
- better path to higher-volume IT inventory

### Tier 2: build after Tier 1

1. BambooHR
2. Rippling
3. SAP SuccessFactors
4. Oracle Taleo

Why:

- useful long-term
- but some of these skew more enterprise, more complex, or less scraper-friendly

### Tier 3: selective only

- custom employer career sites
- regional long-tail platforms
- anything that requires constant reverse engineering without enough job volume

Rule:

- do not build parsers because they are interesting
- build parsers only when expected job yield justifies maintenance cost

## What breaks at each scale

### 100 companies

Likely still manageable with the current structure, but weak in these areas:

- no run history
- no alerting
- manual troubleshooting
- no parser-level reporting

Required changes:

- structured run logs
- per-company success/failure status
- basic daily summary email or Slack digest

### 500 companies

Current design starts to break materially:

- row-by-row DB dedup in `job_scraper/db_importer.py` becomes inefficient
- rate limiting is too naive
- no retry budget means noisy failures
- no queueing or workload partitioning

Required changes:

- batch dedup against a temp table or hash index
- retry with exponential backoff
- parser health table
- company-level concurrency control
- scheduled runs by priority bucket

### 2,000 companies

Without architectural changes, quality will degrade fast:

- parser drift will go unnoticed
- vendor proxy cost can spike
- weak companies will consume too much scrape budget
- freshness guarantees break

Required changes:

- company prioritization by yield
- stale-company throttling
- freshness SLA tracking
- run orchestration with queues
- alerting by expected-volume deviation

### 10,000 companies

This is not realistic on the current architecture for a one-person shop.

What breaks:

- manual parser maintenance
- DB insertion model
- observability
- legal review workload
- proxy/render cost discipline

To operate here, you would need:

- containerized workers
- job queue
- parser registry
- stronger anti-dup system
- formal data retention and compliance workflows

That is not a 6-month target. It is a later-stage system.

## Data enrichment roadmap

### Phase A: deterministic enrichment

Add non-LLM extraction first:

- normalize title
- normalize location
- classify remote / hybrid / onsite
- detect seniority
- detect employment type
- extract salary when explicitly stated

### Phase B: IT skill enrichment

Use a structured IT skill taxonomy:

- languages
- frameworks
- cloud platforms
- data tools
- DevOps tools
- security tools
- certifications

Examples:

- React
- Kubernetes
- Terraform
- AWS
- Python
- .NET
- Snowflake
- Datadog

### Phase C: quality scoring

Per-job score should include:

- freshness
- salary present
- location quality
- duplicate confidence
- parser confidence
- application relevance if downstream feedback exists

## Feed format roadmap

Current output is Indeed-style XML. That is not enough if ITJobCafe wants to become a serious supplier.

Add:

1. Indeed XML
2. Appcast-compatible XML
3. Google for Jobs-friendly schema output
4. HR-XML or partner-specific export templates

Practical rule:

- do not overbuild a generic export engine first
- implement the top 2-3 buyer formats actually needed to win contracts

## Ops roadmap

### Minimum operating stack

- cron or scheduled task runner
- SQLite/Postgres/SQL table for run history
- SendGrid or SES for digests
- Slack for alerts
- Docker container for repeatable runtime
- GitHub Actions for tests/lint/package validation

### Monitoring

Track at least:

- jobs scraped per company
- delta vs previous successful run
- parser error counts
- % companies with zero jobs
- % jobs with missing location
- % jobs with missing salary
- proxy/render cost per run

### Legal and compliance

A practical one-person policy:

- respect robots rules where appropriate
- prefer public JSON endpoints over rendered scraping
- keep clear source attribution and original apply URLs
- do not scrape login-gated systems
- maintain a takedown/opt-out process

## Recommended build order

### Next 30 days

1. add retries and structured logging
2. add parser health tracking
3. add iCIMS parser
4. add SmartRecruiters parser
5. replace row-by-row dedup with batch-safe import logic

### Next 90 days

1. add Jobvite and Ashby
2. add enrichment pipeline
3. add quality scoring
4. add partner export variants

### Next 180 days

1. prioritize company list by yield
2. add company discovery workflow
3. add freshness SLAs and auto-expire logic
4. move from prototype scraper to production job data platform

## Bottom line

The scraper should not aim to be a giant general web crawler. It should aim to be a disciplined IT-job collection engine with better freshness and enrichment than commodity suppliers.

## Vendor references

- iCIMS: https://www.icims.com/
- SmartRecruiters: https://www.smartrecruiters.com/
- Jobvite: https://www.jobvite.com/
- Ashby: https://www.ashbyhq.com/
- BambooHR: https://www.bamboohr.com/
- Rippling: https://www.rippling.com/
- SAP SuccessFactors: https://www.sap.com/
- Oracle Recruiting: https://www.oracle.com/
