import logging
import re
from typing import Optional

from bs4 import BeautifulSoup

from job_scraper.models import Company
from job_scraper.scraper.scraper_client import ScraperClient

logger = logging.getLogger(__name__)

ATS_PATTERNS = {
    "greenhouse": [
        r"boards\.greenhouse\.io/(\w+)",
        r"job-boards\.greenhouse\.io/(\w+)",
    ],
    "lever": [
        r"jobs\.lever\.co/(\w[\w-]*)",
    ],
    "workday": [
        r"([\w-]+)\.wd\d+\.myworkdayjobs\.com",
    ],
}


def detect_ats(url: str) -> tuple[str, str]:
    """Detect ATS type and extract slug from a URL."""
    for ats_type, patterns in ATS_PATTERNS.items():
        for pattern in patterns:
            match = re.search(pattern, url)
            if match:
                return ats_type, match.group(1)
    return "generic", ""


async def find_career_page(
    company_name: str, client: ScraperClient
) -> Optional[Company]:
    """Search for a company's career page and identify its ATS platform."""
    query = f'"{company_name}" careers jobs site'
    search_url = f"https://www.google.com/search?q={query}&num=10"

    html = await client.fetch_page(search_url)
    if not html:
        logger.warning("Could not search for %s career page", company_name)
        return None

    soup = BeautifulSoup(html, "html.parser")
    links = []
    for a_tag in soup.find_all("a", href=True):
        href = a_tag["href"]
        if "/url?q=" in href:
            actual_url = href.split("/url?q=")[1].split("&")[0]
            links.append(actual_url)
        elif href.startswith("http"):
            links.append(href)

    career_keywords = ["career", "jobs", "greenhouse", "lever", "workday", "hiring"]
    for link in links:
        if any(kw in link.lower() for kw in career_keywords):
            ats_type, slug = detect_ats(link)
            return Company(
                name=company_name,
                career_url=link,
                ats_type=ats_type,
                ats_slug=slug or company_name.lower().replace(" ", ""),
            )

    if links:
        return Company(
            name=company_name,
            career_url=links[0],
            ats_type="generic",
            ats_slug=company_name.lower().replace(" ", ""),
        )

    return None
