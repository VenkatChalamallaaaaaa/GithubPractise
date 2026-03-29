# AI Operations

## Objective

Design an operating model where one non-technical operator can run a job-feed business with AI assistance and a small amount of engineering upkeep.

The AI system should reduce review work, not create a second job.

## Design principle

Every agent must do one of two things:

- protect existing revenue
- build the data moat

Anything else is optional.

## Recommended automation stack

- Python scheduled jobs
- cron or Task Scheduler at first, not Kubernetes
- SQLite/Postgres/SQL tables for runs and metrics
- Claude or OpenAI for enrichment and summaries
- SendGrid or SES for digests
- Slack channel for alerts
- GitHub Actions for code checks

## Agent system

### A. Scraper Autopilot

#### Schedule

- daily at `2:00 AM`

#### Responsibilities

- run scrape pipeline
- compare output to historical baselines
- flag companies with abnormal zero-job or steep-drop results
- generate morning summary

#### Inputs

- company list
- parser registry
- historical volume data

#### Outputs

- `jobs scraped`
- `companies failed`
- `companies changed materially`
- suggested parser fixes

#### Monthly AI cost

- low, mostly summarization and anomaly explanation
- estimate: `$20` to `$80`

### B. Data Quality Agent

#### Schedule

- after each successful scrape

#### Responsibilities

- salary extraction
- remote / hybrid / onsite classification
- seniority classification
- IT skill tagging
- location normalization
- quality scoring

#### Why this matters

This is the moat-building agent.

#### Monthly AI cost

Depends on number of new or changed jobs processed.

- lean mode: `$50` to `$200`
- more aggressive enrichment: `$200` to `$600`

Recommendation:

- enrich new or materially changed jobs only

### C. Feed Health Monitor

#### Schedule

- every `6` hours

#### Responsibilities

- check feed generation success
- detect stale jobs
- detect abnormal source drops
- detect job board export failures

#### Outputs

- green / yellow / red digest
- immediate alert on failure

#### Monthly AI cost

- near zero if mostly rule-based
- `$0` to `$20`

### D. Revenue Tracker

#### Schedule

- daily at `8:00 AM`

#### Responsibilities

- pull board revenue reports
- estimate supplier cost
- compute gross-margin view
- identify top performers and underperformers

#### Output example

- yesterday applications
- yesterday clicks
- estimated revenue
- supplier cost estimate
- gross margin estimate

#### Monthly AI cost

- `$10` to `$40`

### E. SEO Content Agent

#### Schedule

- weekly

#### Responsibilities

- draft SEO pages and blog posts from real job data
- suggest refreshes for top pages
- generate category and salary landing pages

#### Guardrail

- no blind auto-publish at first
- human approval required

#### Monthly AI cost

- `$30` to `$150`

### F. Competitor Watch

#### Schedule

- weekly

#### Responsibilities

- watch major niche competitors
- watch supplier positioning changes
- summarize meaningful shifts only

#### Monthly AI cost

- `$10` to `$40`

### G. Employer Outreach

#### Schedule

- weekly

#### Responsibilities

- identify high-value IT companies not yet scraped
- draft outreach or partnership notes
- maintain a simple pipeline

#### Monthly AI cost

- `$10` to `$50`

### H. Site and DB Health

#### Schedule

- every `15` minutes

#### Responsibilities

- uptime checks
- DB connectivity checks
- API health checks

#### AI role

- almost none
- this should be mostly deterministic monitoring

### I. Smart Job Alerts

#### Schedule

- daily

#### Responsibilities

- email matched jobs to subscribed seekers
- rank by skill overlap and freshness

#### Recommendation

- do keyword + skill tags first
- add embeddings later only if needed

## Daily workflow for dad

### Morning

1. read one summary email
2. review red/yellow issues
3. approve or reject blog and outreach drafts
4. ignore the rest unless alerted

### Weekly

1. review revenue trend
2. review top scraped companies
3. approve new targets for parser expansion

## Priority order

1. Scraper Autopilot
2. Feed Health Monitor
3. Data Quality Agent
4. Revenue Tracker
5. SEO Content Agent
6. everything else

## Monthly AI cost estimate

Practical total for an early-stage one-person operation:

- lean mode: `$120` to `$350`
- more aggressive enrichment and content: `$350` to `$900`

Recommendation:

- start lean
- spend AI budget where it improves feed quality or operator visibility

## What to avoid

- too many autonomous agents
- full auto-publish content from day one
- LLMs deciding payment, credential, or deletion actions
- agents that require constant babysitting

## Bottom line

The right AI ops design is not "replace the company with agents." It is "give one operator a dependable control tower and automate the repetitive judgment-lite work."
