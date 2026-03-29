import asyncio

from models import Company
from scraper_client import ScraperClient
from greenhouse_parser import GreenhouseParser
from lever_parser import LeverParser


companies = [
    Company(name="Cloudflare", ats_type="greenhouse", ats_slug="cloudflare"),
    Company(name="Figma", ats_type="greenhouse", ats_slug="figma"),
    Company(name="Netlify", ats_type="lever", ats_slug="netlify"),
]


async def run():

    client = ScraperClient()

    gh_parser = GreenhouseParser(client)
    lever_parser = LeverParser(client)

    for company in companies:

        print(f"\nScraping {company.name}")

        if company.ats_type == "greenhouse":
            jobs = await gh_parser.parse(company)
        else:
            jobs = await lever_parser.parse(company)

        print(f"{len(jobs)} jobs found")

        for job in jobs[:5]:
            print("-", job.title)

    await client.close()


if __name__ == "__main__":
    asyncio.run(run())