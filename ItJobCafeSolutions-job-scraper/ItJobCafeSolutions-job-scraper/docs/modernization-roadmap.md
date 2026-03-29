# Modernization Roadmap

## Strategy

This roadmap is intentionally biased toward survivability, not elegance. A one-person business cannot afford a broad rewrite program. Each phase below is designed to reduce existential risk first, then improve margin, then simplify the stack.

## Phase 1: Security containment

### Goal

Stop the most dangerous exposure immediately.

### Work

1. rotate all exposed DB, SMTP, payment, and API credentials
2. move secrets out of `Web.config` and source control
3. replace raw payment-card handling with hosted/tokenized flows
4. replace plaintext password storage with hashed auth
5. invalidate tokens and force password resets
6. parameterize the highest-risk SQL queries

### Repo areas

- `ItjobCafeApi/Web.config`
- `Jobs4AllApp/Web.config`
- `Jobs4AllApp/Controllers/PaymentController.cs`
- `Jobs4AllApp/Controllers/DirectVendorController.cs`
- `ItjobCafeApi/Controllers/AccountController.cs`
- `ItjobCafeApi/FeedsData/Repositories/*.cs`

### Effort

- `2` to `4` weeks

### Risk

- high, because changes touch auth and payment

### Dependencies

- access to production credentials
- payment gateway support for tokenized flow

## Phase 2: Scraper hardening

### Goal

Make the scraper dependable enough to protect and then grow revenue.

### Work

1. add retries, backoff, and timeout handling
2. add run history and parser health tracking
3. add daily scheduling and alerting
4. containerize scraper runtime
5. add batch dedup and better import logic
6. add basic test coverage around parsers and transforms

### Repo areas

- `job_scraper/main.py`
- `job_scraper/scraper/scraper_client.py`
- `job_scraper/db_importer.py`
- `job_scraper/scraper/ats_parsers/*`

### Effort

- `3` to `6` weeks

### Risk

- medium

### Dependencies

- production scrape target list
- proxy/render vendor account

## Phase 3: Scale to 500+ companies

### Goal

Turn the scraper from demo asset into the core inventory engine.

### Work

1. add Tier-1 ATS parsers
2. prioritize companies by volume and value
3. add enrichment and quality scoring
4. add export formats beyond current Indeed XML
5. build auto-expire and freshness logic

### Effort

- `6` to `12` weeks

### Risk

- medium-high

### Dependencies

- Phase 2 stability
- buyer feedback on data quality

## Phase 4: Public site rebuild or sunset decision

### Goal

Decide whether the consumer-facing site deserves investment.

### Recommendation

Do not rebuild by default.

Decision rule:

- rebuild only if direct traffic, alerts, and employer package revenue prove material
- otherwise keep the site functional and invest in feed/data quality instead

### Options

1. Freeze legacy public site and treat it as a cashflow surface.
2. Rebuild only the highest-value landing pages and alerts flows.
3. Sunset low-value seeker UX that does not drive revenue.

### Effort

- freeze/minimal path: `1` to `2` weeks
- selective rebuild: `4` to `8` weeks
- full rebuild: not recommended now

### Risk

- medium if SEO pages are changed carelessly

## Phase 5: DB consolidation and cloud posture

### Goal

Reduce operational fragility after business risk is lower.

### Work

1. inventory each SQL Server workload
2. separate operational databases from reporting tables
3. move shared secrets into central secret management
4. consolidate where there is actual overlap
5. add backup, restore, and migration playbooks

### Effort

- `4` to `10` weeks depending on production complexity

### Risk

- high if done before application boundaries are understood

### Dependencies

- Phase 1 complete
- application access map

## Recommended order

1. Phase 1 immediately
2. Phase 2 immediately after
3. Phase 3 as the main growth program
4. Phase 4 only after traffic and revenue review
5. Phase 5 last

## What not to do

- do not rewrite all ASP.NET apps first
- do not migrate to cloud just to feel modern
- do not rebuild the public site before the scraper is reliable
- do not start with database consolidation before auth/payment/security are fixed

## Bottom line

The modernization program should be margin-first and risk-first:

- secure the stack
- harden the scraper
- grow direct supply
- then simplify legacy infrastructure
