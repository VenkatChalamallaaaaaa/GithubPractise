import hashlib
import logging
import re
from typing import Optional
from urllib.parse import urljoin

from bs4 import BeautifulSoup

from job_scraper.models import Company, ScrapedJob
from job_scraper.scraper.scraper_client import ScraperClient

logger = logging.getLogger(__name__)

JOB_LINK_PATTERNS = [
    re.compile(r"/job[s]?/", re.IGNORECASE),
    re.compile(r"/career[s]?/", re.IGNORECASE),
    re.compile(r"/position[s]?/", re.IGNORECASE),
    re.compile(r"/opening[s]?/", re.IGNORECASE),
    re.compile(r"/apply/", re.IGNORECASE),
]

TITLE_BLACKLIST = {
    "home", "about", "contact", "login", "sign in", "privacy",
    "terms", "blog", "news", "faq",
}


class GenericParser:
    """Fallback HTML parser for custom career pages."""

    def __init__(self, client: ScraperClient) -> None:
        self._client = client

    async def parse(self, company: Company) -> list[ScrapedJob]:
        html = await self._client.fetch_page(company.career_url, render_js=True)
        if not html:
            logger.warning("Failed to fetch page for %s", company.name)
            return []

        jobs = self._parse_html(html, company)
        logger.info("Parsed %d jobs (generic) for %s", len(jobs), company.name)
        return jobs

    def _parse_html(self, html: str, company: Company) -> list[ScrapedJob]:
        soup = BeautifulSoup(html, "html.parser")
        jobs: list[ScrapedJob] = []
        seen_refs: set[str] = set()

        for a_tag in soup.find_all("a", href=True):
            href = a_tag["href"]
            if not self._is_job_link(href):
                continue

            title = a_tag.get_text(strip=True)
            if not title or len(title) < 5 or title.lower() in TITLE_BLACKLIST:
                continue

            full_url = urljoin(company.career_url, href)
            ref = hashlib.md5(
                f"gen-{company.ats_slug}-{full_url}".encode()
            ).hexdigest()

            if ref in seen_refs:
                continue
            seen_refs.add(ref)

            # Try to extract location from surrounding context
            city, state = self._extract_location_nearby(a_tag)

            jobs.append(
                ScrapedJob(
                    title=title,
                    company=company.name,
                    city=city,
                    state=state,
                    url=full_url,
                    job_reference=ref,
                )
            )

        return jobs

    def _is_job_link(self, href: str) -> bool:
        return any(p.search(href) for p in JOB_LINK_PATTERNS)

    def _extract_location_nearby(self, tag) -> tuple[str, str]:
        parent = tag.find_parent("li") or tag.find_parent("tr") or tag.find_parent("div")
        if not parent:
            return "", ""

        text = parent.get_text(" ", strip=True)
        # Match patterns like "City, ST" or "City, State"
        match = re.search(
            r"([A-Z][a-z]+(?:\s[A-Z][a-z]+)?),\s*([A-Z]{2})\b", text
        )
        if match:
            return match.group(1), match.group(2)
        return "", ""
