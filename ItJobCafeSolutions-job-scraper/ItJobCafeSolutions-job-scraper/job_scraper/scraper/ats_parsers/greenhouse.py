import hashlib
import logging
from datetime import datetime
from typing import Optional

from job_scraper.models import Company, ScrapedJob
from job_scraper.scraper.scraper_client import ScraperClient

logger = logging.getLogger(__name__)

API_BASE = "https://boards-api.greenhouse.io/v1/boards"


class GreenhouseParser:
    """Parse jobs from Greenhouse public API (no scraping needed)."""

    def __init__(self, client: ScraperClient) -> None:
        self._client = client

    async def parse(self, company: Company) -> list[ScrapedJob]:
        slug = company.ats_slug
        url = f"{API_BASE}/{slug}/jobs?content=true"
        data = await self._client.fetch_json(url)

        if not data or "jobs" not in data:
            logger.warning("No Greenhouse jobs found for %s", slug)
            return []

        jobs: list[ScrapedJob] = []
        for item in data["jobs"]:
            job = self._parse_job(item, company)
            if job:
                jobs.append(job)

        logger.info("Parsed %d jobs from Greenhouse for %s", len(jobs), slug)
        return jobs

    def _parse_job(self, item: dict, company: Company) -> Optional[ScrapedJob]:
        try:
            location = item.get("location", {}).get("name", "")
            city, state, zip_code = self._parse_location(location)
            posted_at = None
            if item.get("updated_at"):
                posted_at = datetime.fromisoformat(
                    item["updated_at"].replace("Z", "+00:00")
                )

            job_id = str(item["id"])
            ref = hashlib.md5(
                f"gh-{company.ats_slug}-{job_id}".encode()
            ).hexdigest()

            return ScrapedJob(
                title=item.get("title", ""),
                company=company.name,
                brief_info=self._extract_brief(item.get("content", "")),
                city=city,
                state=state,
                zip_code=zip_code,
                url=item.get("absolute_url", ""),
                job_reference=ref,
                posted_at=posted_at,
                description=item.get("content", ""),
            )
        except Exception:
            logger.exception("Failed to parse Greenhouse job item")
            return None

    def _parse_location(self, location: str) -> tuple[str, str, str]:
        parts = [p.strip() for p in location.split(",")]
        city = parts[0] if len(parts) >= 1 else ""
        state = parts[1] if len(parts) >= 2 else ""
        zip_code = parts[2] if len(parts) >= 3 else ""
        return city, state, zip_code

    def _extract_brief(self, html_content: str) -> str:
        from bs4 import BeautifulSoup

        text = BeautifulSoup(html_content, "html.parser").get_text(" ", strip=True)
        return text[:500] if text else ""
