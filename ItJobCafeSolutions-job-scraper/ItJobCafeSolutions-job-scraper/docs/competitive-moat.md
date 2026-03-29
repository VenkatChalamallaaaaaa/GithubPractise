# Competitive Moat

## Core problem

ITJobCafe is currently too close to a commodity middleman.

Job data already flows through:

- employer ATS
- feed suppliers
- aggregators
- job boards

If ITJobCafe only republishes and reformats commodity inventory, there is no durable moat. A buyer can:

- scrape directly
- buy from Appcast or another supplier
- get broad inventory from a larger aggregator

So the real question is:

Why should a buyer choose ITJobCafe specifically?

## Brutal answer

Today, the moat is weak.

The scraper creates potential, not a moat by itself.

Anyone can scrape Greenhouse and Lever. The moat appears only if ITJobCafe becomes better at one or more of these than general suppliers:

- IT-specific depth
- data quality
- freshness
- buyer integration simplicity

## Moat ranking for a one-person operation

### 1. Data quality as moat

#### Verdict

Real and feasible.

#### Why it matters

Most job feeds are messy:

- duplicates
- stale listings
- weak locations
- missing salary
- low conversion

If ITJobCafe can prove cleaner IT job data than commodity suppliers, buyers have a reason to pay attention.

#### What is required

- dedup across sources
- freshness tracking
- auto-expire dead jobs
- parser confidence
- salary normalization
- quality score per listing

#### Why this is a real moat

Because quality compounds over time when linked to downstream performance.

### 2. IT niche depth

#### Verdict

Real and feasible.

#### Why it matters

General suppliers win on breadth. ITJobCafe should win on precision.

Examples:

- tag cloud platforms
- tag languages and frameworks
- detect security vs infrastructure vs frontend vs data roles
- normalize titles within tech taxonomy

This creates a buyer pitch that generalist sources cannot match easily:

"We are not another generic job feed. We are a cleaner, richer IT job feed."

#### Risk

Only becomes real if the skill taxonomy is structured and maintained consistently.

### 3. One AI-native data product

#### Verdict

Real if kept narrow.

Best first product:

- salary intelligence

Second-best:

- skill demand intelligence

Why:

- derived from the same enrichment work that improves feed quality
- can be sold separately later
- useful for content, SEO, and buyer positioning

What not to build first:

- broad semantic matching API
- candidate-intent analytics platform

Those are too heavy for the current scale.

### 4. Distribution / relationship lock-in

#### Verdict

Real, but secondary.

If buyers depend on:

- your IDs
- your format
- your filters
- your support

switching cost increases.

But this is not enough by itself. Relationship lock-in without superior data just delays churn.

### 5. Speed / freshness

#### Verdict

Useful, but only after scraper reliability exists.

Freshness is valuable if ITJobCafe can actually maintain it. Right now the scraper architecture is not mature enough to promise near-real-time freshness.

This is a phase-2 moat, not phase-1.

### 6. Exclusive / hard-to-get inventory

#### Verdict

Partly real, partly selective.

Custom career sites for high-value IT employers can matter. But building many custom parsers is expensive for a one-person shop.

Best use:

- selectively target top-yield employers with custom career pages

Worst use:

- long-tail parser hobbyism

### 7. Network effects

#### Verdict

Mostly fantasy at current scale.

There is no meaningful network effect today from ~829 demo jobs and limited visible direct-traffic proof. Network effects are an outcome of success, not the first strategy.

## Fantasy list

These are attractive but not practical now:

- "Bloomberg Terminal for IT hiring data" in the near term
- broad AI matching platform before the feed is strong
- massive real-time infrastructure rollout
- full global custom-scrape coverage
- betting on consumer traffic becoming the main moat first

## Best 6-month moat plan

### Build these first

1. Data quality moat
2. IT niche enrichment moat
3. Salary intelligence as the first AI-native add-on

### Why these three compound

- better enrichment improves buyer value
- better enrichment improves SEO content
- salary data improves direct traffic and premium positioning
- better data quality supports better conversion and renegotiation

## Positioning statement

The right pitch is not:

"We are another job feed source."

The right pitch is:

"We are the cleanest and most structured IT job data source for boards that care about quality, freshness, and tech-specific enrichment."

## Bottom line

ITJobCafe should not try to win as the cheapest middleman. It should try to win as the best IT-job data layer in a narrow, disciplined lane.

## Reference set

- Dice: https://www.dice.com/
- Built In: https://builtin.com/
- Wellfound: https://wellfound.com/
- Welcome to the Jungle: https://www.welcometothejungle.com/
- Appcast: https://www.appcast.io/
- Broadbean: https://www.broadbean.com/
- JobTarget: https://www.jobtarget.com/
- Joveo: https://www.joveo.com/
