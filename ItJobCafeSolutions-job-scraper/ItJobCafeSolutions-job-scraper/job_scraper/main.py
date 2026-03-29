import asyncio
import json
import logging
from pathlib import Path

import click

from job_scraper.config import settings
from job_scraper.models import Company, ScrapedJob


def _setup_logging() -> None:
    logging.basicConfig(
        level=getattr(logging, settings.log_level.upper(), logging.INFO),
        format="%(asctime)s [%(levelname)s] %(name)s: %(message)s",
    )


@click.group()
def cli() -> None:
    """ITJobCafe Job Scraper - scrape jobs directly from employer career pages."""
    _setup_logging()


@cli.command()
def extract_companies() -> None:
    """Extract top companies from the database."""
    from job_scraper.company_extractor import extract_companies_from_db, save_agencies

    companies = extract_companies_from_db()
    save_agencies(companies)
    click.echo(f"Extracted {len(companies)} companies. Saved to agencies.yaml")
    for c in companies[:10]:
        click.echo(f"  {c.name} ({c.job_count} jobs)")
    if len(companies) > 10:
        click.echo(f"  ... and {len(companies) - 10} more")


@cli.command()
def find_careers() -> None:
    """Find career page URLs for companies in agencies.yaml."""
    from job_scraper.company_extractor import load_agencies, save_agencies
    from job_scraper.scraper.career_page_finder import find_career_page
    from job_scraper.scraper.scraper_client import ScraperClient

    async def _run() -> None:
        companies = load_agencies()
        client = ScraperClient()
        updated = []

        for company in companies:
            if company.career_url:
                updated.append(company)
                continue

            click.echo(f"Searching for {company.name} career page...")
            result = await find_career_page(company.name, client)
            if result:
                result.job_count = company.job_count
                result.enabled = company.enabled
                updated.append(result)
                click.echo(f"  Found: {result.career_url} ({result.ats_type})")
            else:
                company.enabled = False
                updated.append(company)
                click.echo(f"  Not found, disabled.")

        await client.close()
        save_agencies(updated)
        click.echo(f"Updated {len(updated)} companies in agencies.yaml")

    asyncio.run(_run())


@cli.command()
@click.option("--company", "-c", help="Scrape a specific company (by name)")
@click.option("--output", "-o", help="Output JSON file for scraped jobs")
def scrape(company: str | None, output: str | None) -> None:
    """Scrape jobs from configured employer career pages."""

    async def _run() -> list[ScrapedJob]:
        from job_scraper.company_extractor import load_agencies
        from job_scraper.scraper.ats_parsers import (
            GenericParser,
            GreenhouseParser,
            LeverParser,
            WorkdayParser,
        )
        from job_scraper.scraper.scraper_client import ScraperClient

        companies = load_agencies()
        if company:
            companies = [c for c in companies if company.lower() in c.name.lower()]

        if not companies:
            click.echo("No companies to scrape. Run extract-companies first.")
            return []

        client = ScraperClient()
        parsers = {
            "greenhouse": GreenhouseParser(client),
            "lever": LeverParser(client),
            "workday": WorkdayParser(client),
            "generic": GenericParser(client),
        }

        all_jobs: list[ScrapedJob] = []
        for comp in companies:
            if not comp.enabled:
                continue

            parser = parsers.get(comp.ats_type, parsers["generic"])
            click.echo(f"Scraping {comp.name} ({comp.ats_type})...")
            try:
                jobs = await parser.parse(comp)
                all_jobs.extend(jobs)
                click.echo(f"  Found {len(jobs)} jobs")
            except Exception as e:
                click.echo(f"  Error: {e}")

        await client.close()
        return all_jobs

    all_jobs = asyncio.run(_run())

    # Save intermediate results as JSON
    out_dir = Path(settings.xml_output_dir)
    out_dir.mkdir(parents=True, exist_ok=True)
    out_file = output or str(out_dir / "scraped_jobs.json")

    with open(out_file, "w") as f:
        json.dump([j.model_dump(mode="json") for j in all_jobs], f, indent=2, default=str)

    click.echo(f"Total: {len(all_jobs)} jobs scraped. Saved to {out_file}")


@cli.command()
@click.option("--input", "-i", "input_file", help="Input JSON file of scraped jobs")
@click.option("--output", "-o", help="Output XML file path")
def generate_xml(input_file: str | None, output: str | None) -> None:
    """Generate Indeed-compatible XML feed from scraped jobs."""
    from job_scraper.xml_generator import generate_xml as gen_xml

    out_dir = Path(settings.xml_output_dir)
    in_file = input_file or str(out_dir / "scraped_jobs.json")

    if not Path(in_file).exists():
        click.echo(f"Input file not found: {in_file}. Run 'scrape' first.")
        return

    with open(in_file, "r") as f:
        raw_jobs = json.load(f)

    jobs = [ScrapedJob(**j) for j in raw_jobs]
    path = gen_xml(jobs, output)
    click.echo(f"Generated XML feed with {len(jobs)} jobs at {path}")


@cli.command()
@click.option("--input", "-i", "input_file", help="Input JSON file of scraped jobs")
def import_db(input_file: str | None) -> None:
    """Import scraped jobs into tbl_JobMaster (SourceID=70)."""
    from job_scraper.db_importer import import_jobs

    out_dir = Path(settings.xml_output_dir)
    in_file = input_file or str(out_dir / "scraped_jobs.json")

    if not Path(in_file).exists():
        click.echo(f"Input file not found: {in_file}. Run 'scrape' first.")
        return

    with open(in_file, "r") as f:
        raw_jobs = json.load(f)

    jobs = [ScrapedJob(**j) for j in raw_jobs]
    inserted, skipped = import_jobs(jobs)
    click.echo(f"Imported {inserted} jobs, skipped {skipped} duplicates")


@cli.command()
@click.option("--company", "-c", help="Scrape a specific company (by name)")
def run(company: str | None) -> None:
    """Full pipeline: scrape + generate XML + import to DB."""
    from click.testing import CliRunner

    runner = CliRunner()

    # Scrape
    args = []
    if company:
        args.extend(["-c", company])
    result = runner.invoke(scrape, args)
    click.echo(result.output)
    if result.exit_code != 0:
        return

    # Generate XML
    result = runner.invoke(generate_xml, [])
    click.echo(result.output)

    # Import to DB
    result = runner.invoke(import_db, [])
    click.echo(result.output)


if __name__ == "__main__":
    cli()
