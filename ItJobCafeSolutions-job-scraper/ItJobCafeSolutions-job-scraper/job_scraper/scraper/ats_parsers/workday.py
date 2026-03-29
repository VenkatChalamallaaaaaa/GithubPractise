import hashlib
import logging
import re
from typing import Optional

from bs4 import BeautifulSoup

from job_scraper.models import Company, ScrapedJob
from job_scraper.scraper.scraper_client import ScraperClient

logger = logging.getLogger(__name__)


class WorkdayParser:
    """Parse jobs from Workday career pages (requires JS rendering)."""

    def __init__(self, client: ScraperClient) -> None:
        self._client = client

    async def parse(self, company: Company) -> list[ScrapedJob]:
        html = await self._client.fetch_page(company.career_url, render_js=True)
        if not html:
            logger.warning("Failed to fetch Workday page for %s", company.name)
            return []

        jobs = self._parse_html(html, company)
        logger.info("Parsed %d jobs from Workday for %s", len(jobs), company.name)
        return jobs

    def _parse_html(self, html: str, company: Company) -> list[ScrapedJob]:
        soup = BeautifulSoup(html, "html.parser")
        jobs: list[ScrapedJob] = []

        # Workday uses data-automation-id attributes
        job_cards = soup.select("[data-automation-id='jobTitle']")
        if not job_cards:
            # Fallback: look for common Workday patterns
            job_cards = soup.select("a[href*='/job/']")

        for card in job_cards:
            job = self._parse_card(card, soup, company)
            if job:
                jobs.append(job)

        return jobs

    def _parse_card(
        self, card, soup: BeautifulSoup, company: Company
    ) -> Optional[ScrapedJob]:
        try:
            title = card.get_text(strip=True)
            if not title:
                return None

            href = card.get("href", "")
            if href and not href.startswith("http"):
                # Reconstruct full URL from career_url base
                base = re.match(r"(https?://[^/]+)", company.career_url)
                if base:
                    href = base.group(1) + href

            # Try to find location near the card
            parent = card.find_parent("li") or card.find_parent("div")
            location = ""
            if parent:
                loc_el = parent.select_one(
                    "[data-automation-id='locations']"
                ) or parent.find(string=re.compile(r"\b[A-Z]{2}\b"))
                if loc_el:
                    location = (
                        loc_el.get_text(strip=True)
                        if hasattr(loc_el, "get_text")
                        else str(loc_el).strip()
                    )

            city, state, zip_code = self._parse_location(location)

            ref = hashlib.md5(
                f"wd-{company.ats_slug}-{title}-{location}".encode()
            ).hexdigest()

            return ScrapedJob(
                title=title,
                company=company.name,
                city=city,
                state=state,
                zip_code=zip_code,
                url=href or company.career_url,
                job_reference=ref,
                description="",
            )
        except Exception:
            logger.exception("Failed to parse Workday card")
            return None

    def _parse_location(self, location: str) -> tuple[str, str, str]:
        parts = [p.strip() for p in location.split(",")]
        city = parts[0] if len(parts) >= 1 else ""
        state = parts[1] if len(parts) >= 2 else ""
        zip_code = parts[2] if len(parts) >= 3 else ""
        return city, state, zip_code
