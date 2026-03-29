"""Quick demo -- no DB, no scraping API key needed.

Hits Greenhouse and Lever public JSON APIs directly (free, no auth),
generates an Indeed-format XML feed you can open in a browser.
"""

import asyncio
import json
from datetime import datetime
from pathlib import Path

from job_scraper.models import Company, ScrapedJob
from job_scraper.scraper.scraper_client import ScraperClient
from job_scraper.scraper.ats_parsers.greenhouse import GreenhouseParser
from job_scraper.scraper.ats_parsers.lever import LeverParser
from job_scraper.xml_generator import generate_xml

# Real companies with public ATS APIs -- no scraping service needed
DEMO_COMPANIES = [
    Company(name="Cloudflare", career_url="", ats_type="greenhouse", ats_slug="cloudflare"),
    Company(name="Figma", career_url="", ats_type="greenhouse", ats_slug="figma"),
    Company(name="Discord", career_url="", ats_type="greenhouse", ats_slug="discord"),
    Company(name="Netlify", career_url="", ats_type="lever", ats_slug="netlify"),
]


async def run_demo() -> None:
    client = ScraperClient()
    gh_parser = GreenhouseParser(client)
    lever_parser = LeverParser(client)

    all_jobs: list[ScrapedJob] = []

    for company in DEMO_COMPANIES:
        print(f"\nScraping {company.name} ({company.ats_type})...")
        try:
            if company.ats_type == "greenhouse":
                jobs = await gh_parser.parse(company)
            else:
                jobs = await lever_parser.parse(company)

            all_jobs.extend(jobs)
            print(f"  -> {len(jobs)} jobs found")

            # Show first 3 titles
            for j in jobs[:3]:
                loc = ", ".join(filter(None, [j.city, j.state]))
                print(f"     - {j.title}" + (f" ({loc})" if loc else ""))
            if len(jobs) > 3:
                print(f"     ... and {len(jobs) - 3} more")

        except Exception as e:
            print(f"  -> Error: {e}")

    await client.close()

    if not all_jobs:
        print("\nNo jobs fetched. Check your internet connection.")
        return

    # Save JSON
    out_dir = Path(__file__).parent / "output"
    out_dir.mkdir(exist_ok=True)

    json_path = out_dir / "demo_jobs.json"
    with open(json_path, "w") as f:
        json.dump([j.model_dump(mode="json") for j in all_jobs], f, indent=2, default=str)

    # Generate XML
    xml_path = str(out_dir / "demo_feed.xml")
    generate_xml(all_jobs, xml_path)

    print(f"\n{'='*50}")
    print(f"DONE -- {len(all_jobs)} total jobs scraped from {len(DEMO_COMPANIES)} companies")
    print(f"  JSON: {json_path}")
    print(f"  XML:  {xml_path}")
    print(f"\nOpen the XML in a browser to see the Indeed-format feed.")


if __name__ == "__main__":
    asyncio.run(run_demo())
