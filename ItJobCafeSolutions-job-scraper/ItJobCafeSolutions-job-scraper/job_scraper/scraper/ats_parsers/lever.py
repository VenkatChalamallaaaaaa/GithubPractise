import hashlib
import logging
from datetime import datetime
from typing import Optional

from job_scraper.models import Company, ScrapedJob
from job_scraper.scraper.scraper_client import ScraperClient

logger = logging.getLogger(__name__)

API_BASE = "https://api.lever.co/v0/postings"


class LeverParser:
    """Parse jobs from Lever public API (no scraping needed)."""

    def __init__(self, client: ScraperClient) -> None:
        self._client = client

    async def parse(self, company: Company) -> list[ScrapedJob]:
        slug = company.ats_slug
        url = f"{API_BASE}/{slug}?mode=json"
        data = await self._client.fetch_json(url)

        if not data or not isinstance(data, list):
            logger.warning("No Lever jobs found for %s", slug)
            return []

        jobs: list[ScrapedJob] = []
        for item in data:
            job = self._parse_job(item, company)
            if job:
                jobs.append(job)

        logger.info("Parsed %d jobs from Lever for %s", len(jobs), slug)
        return jobs

    def _parse_job(self, item: dict, company: Company) -> Optional[ScrapedJob]:
        try:
            location = item.get("categories", {}).get("location", "")
            city, state, zip_code = self._parse_location(location)

            posted_at = None
            if item.get("createdAt"):
                posted_at = datetime.fromtimestamp(item["createdAt"] / 1000)

            job_id = item.get("id", "")
            ref = hashlib.md5(
                f"lever-{company.ats_slug}-{job_id}".encode()
            ).hexdigest()

            description = item.get("descriptionPlain", "") or item.get(
                "description", ""
            )

            return ScrapedJob(
                title=item.get("text", ""),
                company=company.name,
                brief_info=description[:500],
                city=city,
                state=state,
                zip_code=zip_code,
                url=item.get("hostedUrl", ""),
                job_reference=ref,
                posted_at=posted_at,
                description=description,
            )
        except Exception:
            logger.exception("Failed to parse Lever job item")
            return None

    def _parse_location(self, location: str) -> tuple[str, str, str]:
        parts = [p.strip() for p in location.split(",")]
        city = parts[0] if len(parts) >= 1 else ""
        state = parts[1] if len(parts) >= 2 else ""
        zip_code = parts[2] if len(parts) >= 3 else ""
        return city, state, zip_code
