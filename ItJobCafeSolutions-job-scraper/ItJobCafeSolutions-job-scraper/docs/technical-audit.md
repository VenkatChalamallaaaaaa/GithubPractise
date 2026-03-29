# ITJobCafe Technical Audit

## Executive summary

The codebase is operationally useful but technically fragile. The main problem is not style or framework age by itself. The problem is that revenue-critical systems are running on a stack with severe security exposure, legacy frontend dependencies, and almost no operational safety around the new scraper.

If this were a funded engineering org, the recommendation would be a broad rewrite. For a one-person business, that would be the wrong answer. The correct answer is:

1. immediately remove the most dangerous security exposure
2. harden the scraper because it is the future margin engine
3. keep legacy apps running only where they still serve revenue
4. retire or freeze dead weight instead of rewriting everything

## Critical findings

### 1. Database credentials are committed to source control

Evidence:

- `ItjobCafeApi/Web.config`

Observed in repo:

- multiple SQL Server IPs and ports
- database usernames
- plaintext passwords

This is a critical incident, not ordinary tech debt.

Immediate actions:

1. rotate every exposed database password
2. rotate any related app/service credentials
3. move secrets to environment variables or a secret store
4. scrub future commits and lock down repo access

### 2. Payment credentials are hardcoded

Evidence:

- `Jobs4AllApp/Controllers/PaymentController.cs`
- `Jobs4AllApp/Controllers/DirectVendorController.cs`
- `Jobs4AllApp/Web.config`

Observed in repo:

- hardcoded Authorize.Net login and transaction key
- SMTP credentials in config

Risk:

- direct payment compromise
- account takeover of merchant tooling
- PCI and compliance problems

### 3. Raw payment card fields are handled in app code

Evidence:

- `Jobs4AllApp/Models/PaymentManagement/PaymentModel.cs`
- `Jobs4AllApp/Controllers/PaymentController.cs`
- `Jobs4AllApp/Controllers/DirectVendorController.cs`

Observed fields:

- `CardNumber`
- `SecurityID`
- expiry fields

The controllers move raw PAN/CVV-like values through server-side application code and API payloads. That is the wrong architecture unless the business is intentionally taking full PCI scope, which it should not be.

Recommendation:

- replace with hosted payment fields or tokenization
- stop persisting or forwarding raw card data through your application layer

### 4. Passwords are effectively plaintext

Evidence:

- `ItjobCafeApi/Controllers/AccountController.cs`
- `ItjobCafeApp/Models/StatesClass.cs`

Observed:

- `PasswordCheck` compares plaintext values
- registration and reset write raw password values
- token generation uses the stored password
- seeded credentials appear in code

This is a severe authentication design failure.

Recommendation:

- migrate to salted password hashing
- invalidate all current auth tokens
- require password resets after migration

### 5. Systemic SQL injection risk

Evidence:

- `ItjobCafeApi/FeedsData/Repositories/DashBoardRepository.cs`
- `ItjobCafeApi/FeedsData/Repositories/ResumeManagementRepository.cs`
- `ItjobCafeApi/FeedsData/Repositories/JobSeekerRepository.cs`

The repository layer uses widespread string concatenation for SQL statements with user-controllable values such as:

- dates
- search keys
- usernames
- job IDs

This is not a one-off bug. It is a repository pattern problem.

Recommendation:

- parameterize queries starting with public or admin-facing search/report endpoints
- prioritize anything touching login, resumes, payment, reporting filters, or job detail retrieval

## Architecture review

### Solution shape

- `ItjobCafeApi`: legacy ASP.NET Web API backend
- `Jobs4AllApp`: public job site and employer/payment flows
- `ItjobCafeApp`: separate seeker-facing app
- `ItjobCafeDashboard`: internal reporting and Appcast management
- `job_scraper`: new Python scraper and XML generator

Controller count in repo:

- `25` under `ItjobCafeApi/Controllers`
- `61` `*Controller.cs` files across the full solution

### Frontend stack

The web apps use AngularJS 1.x plus legacy ASP.NET MVC views.

Evidence:

- `Jobs4AllApp/packages.config`
- `Jobs4AllApp/Scripts/angular.js`
- `Jobs4AllApp/Views/Shared/_Layout.cshtml`
- `ItjobCafeApp/Views/SoftPro/Jobs.cshtml`

Observed:

- AngularJS package `1.2.0` in repo
- CDN usage of AngularJS `1.4.6` and `1.4.9` in views

Conclusion:

- frontend stack is long past end-of-life
- keep it stable, do not expand it

### Backend stack

The ASP.NET apps are legacy but survivable if frozen and isolated. The problem is not `.NET 4.8` alone; the problem is insecure coding patterns and fragmented app surfaces.

### Database topology

The repo shows three SQL Server endpoints in config. That strongly suggests fragmented operational ownership and duplicated credentials rather than deliberate isolation.

Practical recommendation:

- do not consolidate databases first
- first consolidate credential handling and access policy
- then reduce app/database coupling

## Scraper audit

### What is good

- small codebase
- clean CLI entrypoint in `job_scraper/main.py`
- environment-based config in `job_scraper/config.py`
- direct JSON parsers for Greenhouse and Lever
- XML generation already exists

### What is weak

- no visible automated tests
- no retry/backoff policy in `job_scraper/scraper/scraper_client.py`
- no parser health registry
- no durable run history
- no alerting or SLA logic
- Workday parser relies on brittle HTML heuristics in `job_scraper/scraper/ats_parsers/workday.py`
- generic parser relies on link-pattern guessing in `job_scraper/scraper/ats_parsers/generic.py`
- DB dedup is row-by-row in `job_scraper/db_importer.py`

### Consequence

The scraper is promising as a prototype, but it is not yet safe to treat as a production replacement for supplier feeds.

## Tech debt score

Scale:

- `1` = low debt
- `10` = critical debt / rewrite risk

| Component | Score | Why |
|---|---:|---|
| `ItjobCafeApi` | 9 | exposed secrets, plaintext auth, dynamic SQL, legacy coupling |
| `Jobs4AllApp` | 9 | payment risk, AngularJS legacy, mixed responsibilities |
| `ItjobCafeApp` | 7 | legacy app surface, lower strategic value, old frontend |
| `ItjobCafeDashboard` | 7 | operationally useful, but tied to brittle repo and SQL patterns |
| `job_scraper` | 5 | young and fixable, but not production-grade yet |
| Database architecture | 8 | multiple servers, shared secrets, unclear ownership boundaries |

## Essential vs dead weight

### Essential

- `job_scraper/`
  - this is the only clear path to better margins
- `ItjobCafeDashboard/`
  - useful while feed partnerships still matter
- the minimum backend/API surface needed to serve feeds, jobs, and employer billing

### Keep but freeze

- `Jobs4AllApp/`
  - keep only if it still drives real revenue via employer packages, ads, and SEO pages
- `ItjobCafeApi/`
  - keep as a stabilizing backend while extracting critical functions

### Candidate dead weight

- duplicate or low-value app surfaces in `ItjobCafeApp/`
- legacy seeker workflows that do not clearly contribute to feed revenue, direct applications, or employer revenue

Brutal answer:

If a feature does not support one of these three outcomes, it should be frozen or removed:

- better syndication revenue
- lower supplier dependency
- more direct high-intent applications

## Recommended order of work

1. rotate secrets and stop committing them
2. move payment handling out of raw-card mode
3. replace plaintext auth and token logic
4. parameterize the highest-risk SQL paths
5. harden the scraper before touching cosmetic modernization

## Bottom line

The legacy apps are not the main strategic asset. The scraper and the data pipeline are. The legacy stack should be treated as an aging shell around a business that needs a stronger data core.
